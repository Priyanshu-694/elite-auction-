using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EliteAuctions
{
    public partial class Analytics : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindAuctions();
                    BindRoles();
                    LoadAnalytics();
                }
                catch (SqlException ex)
                {
                    ShowDatabaseError(ex);
                }
                catch (ConfigurationErrorsException ex)
                {
                    ShowConfigurationError(ex);
                }
            }
        }

        protected void ddlAuction_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                BindRoles();
                LoadAnalytics();
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowConfigurationError(ex);
            }
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            try
            {
                LoadAnalytics();
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                ShowConfigurationError(ex);
            }
        }

        private void BindAuctions()
        {
            ddlAuction.Items.Clear();
            ddlAuction.Items.Add(new ListItem("All auctions", ""));

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT AuctionId, Title FROM dbo.Auctions ORDER BY CreatedAt DESC, Title;", connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    ddlAuction.Items.Add(new ListItem(
                        Convert.ToString(reader["Title"]),
                        Convert.ToString(reader["AuctionId"])));
                }
            }
        }

        private void BindRoles()
        {
            string selectedRole = ddlRole.SelectedValue;
            ddlRole.Items.Clear();
            ddlRole.Items.Add(new ListItem("All categories", ""));

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT DISTINCT RoleOrPosition
                  FROM dbo.Players
                  WHERE (@AuctionId IS NULL OR AuctionId = @AuctionId)
                  ORDER BY RoleOrPosition;", connection))
            {
                AddAuctionParameter(command);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string role = Convert.ToString(reader["RoleOrPosition"]);
                        ddlRole.Items.Add(new ListItem(role, role));
                    }
                }
            }

            ListItem matchingRole = ddlRole.Items.FindByValue(selectedRole);
            if (matchingRole != null)
            {
                ddlRole.SelectedValue = selectedRole;
            }
        }

        private void LoadAnalytics()
        {
            DateTime? startDate;
            DateTime? endDate;
            if (!TryGetDateFilters(out startDate, out endDate))
            {
                return;
            }

            BindSummary(startDate, endDate);
            BindRoleStats(startDate, endDate);
            BindTopPlayers(startDate, endDate);
            pnlFilterError.Visible = false;
            pnlError.Visible = false;
            pnlAnalytics.Visible = true;
        }

        private bool TryGetDateFilters(out DateTime? startDate, out DateTime? endDate)
        {
            startDate = null;
            endDate = null;
            DateTime parsedDate;

            if (!String.IsNullOrWhiteSpace(txtStartDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtStartDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
                {
                    ShowFilterError("Enter a valid start sale date.");
                    return false;
                }

                startDate = parsedDate.Date;
            }

            if (!String.IsNullOrWhiteSpace(txtEndDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtEndDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
                {
                    ShowFilterError("Enter a valid end sale date.");
                    return false;
                }

                endDate = parsedDate.Date;
            }

            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                ShowFilterError("The start sale date must be on or before the end sale date.");
                return false;
            }

            if (endDate.HasValue && endDate.Value == DateTime.MaxValue.Date)
            {
                ShowFilterError("The end sale date must be earlier than 9999-12-31.");
                return false;
            }

            return true;
        }

        private void BindSummary(DateTime? startDate, DateTime? endDate)
        {
            const string sql = @"
                SELECT
                    COUNT(*) AS PlayerCount,
                    SUM(CASE WHEN Status = N'Sold' THEN 1 ELSE 0 END) AS SoldCount,
                    COALESCE(SUM(CASE WHEN Status = N'Sold' THEN SoldPrice ELSE 0 END), 0) AS TotalSpend,
                    COALESCE(AVG(CASE WHEN Status = N'Sold' AND SoldPrice > 0 THEN SoldPrice END), 0) AS AverageSoldPrice
                FROM dbo.Players
                WHERE (@AuctionId IS NULL OR AuctionId = @AuctionId)
                  AND (@Role IS NULL OR RoleOrPosition = @Role)
                  AND (@StartDate IS NULL OR SoldAt >= @StartDate)
                  AND (@EndDateExclusive IS NULL OR SoldAt < @EndDateExclusive);";

            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddFilterParameters(command, startDate, endDate);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        litPlayerCount.Text = Convert.ToInt32(reader["PlayerCount"]).ToString("N0");
                        litSoldCount.Text = Convert.ToInt32(reader["SoldCount"]).ToString("N0");
                        litTotalSpend.Text = Money.FormatCompact(Convert.ToDecimal(reader["TotalSpend"]));
                        litAverageSoldPrice.Text = Money.FormatCompact(Convert.ToDecimal(reader["AverageSoldPrice"]));
                    }
                }
            }
        }

        private void BindRoleStats(DateTime? startDate, DateTime? endDate)
        {
            const string sql = @"
                SELECT RoleOrPosition, SUM(SoldPrice) AS TotalSpend
                FROM dbo.Players
                WHERE Status = N'Sold'
                  AND (@AuctionId IS NULL OR AuctionId = @AuctionId)
                  AND (@Role IS NULL OR RoleOrPosition = @Role)
                  AND (@StartDate IS NULL OR SoldAt >= @StartDate)
                  AND (@EndDateExclusive IS NULL OR SoldAt < @EndDateExclusive)
                GROUP BY RoleOrPosition
                ORDER BY TotalSpend DESC, RoleOrPosition;";

            List<RoleStat> stats = new List<RoleStat>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddFilterParameters(command, startDate, endDate);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stats.Add(new RoleStat
                        {
                            Role = Convert.ToString(reader["RoleOrPosition"]),
                            TotalSpend = Convert.ToDecimal(reader["TotalSpend"])
                        });
                    }
                }
            }

            decimal maximumSpend = 0m;
            foreach (RoleStat stat in stats)
            {
                if (stat.TotalSpend > maximumSpend)
                {
                    maximumSpend = stat.TotalSpend;
                }
            }

            foreach (RoleStat stat in stats)
            {
                decimal width = maximumSpend == 0m ? 0m : Math.Round(stat.TotalSpend / maximumSpend * 100m, 1);
                stat.BarWidth = width.ToString("0.#", CultureInfo.InvariantCulture);
                stat.FormattedSpend = Money.FormatCompact(stat.TotalSpend);
            }

            rptRoleStats.DataSource = stats;
            rptRoleStats.DataBind();
        }

        private void BindTopPlayers(DateTime? startDate, DateTime? endDate)
        {
            const string sql = @"
                SELECT TOP (5)
                    FullName,
                    RoleOrPosition,
                    BasePrice,
                    SoldPrice,
                    CONVERT(decimal(38, 2), ((SoldPrice - BasePrice) / NULLIF(BasePrice, 0)) * 100) AS EscalationPercent
                FROM dbo.Players
                WHERE Status = N'Sold'
                  AND BasePrice > 0
                  AND (@AuctionId IS NULL OR AuctionId = @AuctionId)
                  AND (@Role IS NULL OR RoleOrPosition = @Role)
                  AND (@StartDate IS NULL OR SoldAt >= @StartDate)
                  AND (@EndDateExclusive IS NULL OR SoldAt < @EndDateExclusive)
                ORDER BY (SoldPrice - BasePrice) / NULLIF(BasePrice, 0) DESC, SoldPrice DESC;";

            List<PlayerEscalation> players = new List<PlayerEscalation>();
            using (SqlConnection connection = OpenConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddFilterParameters(command, startDate, endDate);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal soldPrice = Convert.ToDecimal(reader["SoldPrice"]);
                        decimal basePrice = Convert.ToDecimal(reader["BasePrice"]);
                        players.Add(new PlayerEscalation
                        {
                            Name = Convert.ToString(reader["FullName"]),
                            Role = Convert.ToString(reader["RoleOrPosition"]),
                            FormattedSoldPrice = Money.Format(soldPrice),
                            FormattedBasePrice = Money.Format(basePrice),
                            EscalationPercent = Convert.ToDecimal(reader["EscalationPercent"]).ToString("0.##", CultureInfo.InvariantCulture)
                        });
                    }
                }
            }

            rptTopPlayers.DataSource = players;
            rptTopPlayers.DataBind();
        }

        private void AddFilterParameters(SqlCommand command, DateTime? startDate, DateTime? endDate)
        {
            AddAuctionParameter(command);
            SqlParameter roleParameter = command.Parameters.Add("@Role", SqlDbType.NVarChar, 50);
            roleParameter.Value = String.IsNullOrWhiteSpace(ddlRole.SelectedValue)
                ? (object)DBNull.Value
                : ddlRole.SelectedValue;
            command.Parameters.Add("@StartDate", SqlDbType.Date).Value =
                startDate.HasValue ? (object)startDate.Value : DBNull.Value;
            command.Parameters.Add("@EndDateExclusive", SqlDbType.Date).Value =
                endDate.HasValue ? (object)endDate.Value.AddDays(1) : DBNull.Value;
        }

        private void AddAuctionParameter(SqlCommand command)
        {
            SqlParameter auctionParameter = command.Parameters.Add("@AuctionId", SqlDbType.Int);
            int auctionId;
            auctionParameter.Value = Int32.TryParse(ddlAuction.SelectedValue, out auctionId)
                ? (object)auctionId
                : DBNull.Value;
        }

        private static SqlConnection OpenConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["EliteAuctions"];
            if (settings == null || String.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException("The EliteAuctions connection string is missing.");
            }

            SqlConnection connection = new SqlConnection(settings.ConnectionString);
            connection.Open();
            return connection;
        }

        private void ShowDatabaseError(SqlException exception)
        {
            System.Diagnostics.Trace.TraceError("Analytics database error: {0}", exception);
            ShowError("Analytics could not load from the database. Verify the SQL Server connection and run the database setup script.");
        }

        private void ShowConfigurationError(ConfigurationErrorsException exception)
        {
            System.Diagnostics.Trace.TraceError("Analytics configuration error: {0}", exception);
            ShowError("Analytics could not load because the EliteAuctions database connection is not configured.");
        }

        private void ShowError(string message)
        {
            litError.Text = Server.HtmlEncode(message);
            pnlError.Visible = true;
            pnlAnalytics.Visible = false;
        }

        private void ShowFilterError(string message)
        {
            pnlFilterError.Visible = true;
            litFilterError.Text = Server.HtmlEncode(message);
        }

        private sealed class RoleStat
        {
            public string Role { get; set; }
            public decimal TotalSpend { get; set; }
            public string BarWidth { get; set; }
            public string FormattedSpend { get; set; }
        }

        private sealed class PlayerEscalation
        {
            public string Name { get; set; }
            public string Role { get; set; }
            public string FormattedSoldPrice { get; set; }
            public string FormattedBasePrice { get; set; }
            public string EscalationPercent { get; set; }
        }
    }
}
