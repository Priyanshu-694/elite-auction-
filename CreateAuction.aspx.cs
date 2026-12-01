using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class CreateAuction : System.Web.UI.Page
    {
        public int CurrentStep
        {
            get => ViewState["CurrentStep"] != null ? (int)ViewState["CurrentStep"] : 1;
            set => ViewState["CurrentStep"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!CanCreateAuction())
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CurrentStep = 1;
                ddlSport.Items.Clear();
                foreach (string sport in AuctionDataService.GetSports())
                {
                    ddlSport.Items.Add(new ListItem(sport, sport));
                }

                if (Session["UserName"] != null)
                {
                    txtOrganizer.Text = Session["UserName"].ToString();
                }

                UpdateStepVisibility();
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            pnlCreateError.Visible = false;
            if (CurrentStep < 5)
            {
                if (CurrentStep == 1)
                {
                    Page.Validate("Step1");
                    if (!Page.IsValid)
                    {
                        return;
                    }
                }

                if (CurrentStep == 3 && !HasValidBudgetSettings())
                {
                    return;
                }

                if (CurrentStep == 4 && !HasValidSquadSettings())
                {
                    return;
                }

                CurrentStep++;
                if (CurrentStep == 5)
                {
                    litSummaryName.Text = Server.HtmlEncode(txtTitle.Text.Trim());
                    litSummarySport.Text = Server.HtmlEncode(ddlSport.SelectedItem.Text);
                    decimal purse;
                    Decimal.TryParse(txtPurse.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out purse);
                    litSummaryPurse.Text = Money.Format(purse);
                    litSummaryTeams.Text = Server.HtmlEncode(txtTotalTeams.Text);
                    if (String.IsNullOrEmpty(GeneratedCode))
                    {
                        GeneratedCode = AuctionDataService.GenerateAccessCode();
                    }

                    litGeneratedCode.Text = Server.HtmlEncode(GeneratedCode);
                    btnNext.Text = "Create Auction & Open Lobby";
                }
                UpdateStepVisibility();
            }
            else
            {
                int organizerId;
                if (!CanCreateAuction()
                    || !Int32.TryParse(Convert.ToString(Session["UserId"]), out organizerId))
                {
                    ShowError("Sign in with an organizer, team owner, or administrator account before creating an auction.");
                    return;
                }

                try
                {
                    DateTime? scheduledTime = null;
                    if (!String.IsNullOrWhiteSpace(txtAuctionDate.Text))
                    {
                        DateTime scheduledAt;
                        if (!DateTime.TryParseExact(
                            txtAuctionDate.Text,
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out scheduledAt))
                        {
                            ShowError("Enter a valid auction date.");
                            return;
                        }

                        scheduledTime = scheduledAt;
                    }

                    AuctionCreationRequest request = new AuctionCreationRequest
                    {
                        Title = txtTitle.Text.Trim(),
                        Sport = ddlSport.SelectedValue,
                        AccessCode = GeneratedCode,
                        OrganizerId = organizerId,
                        SalaryCapPerTeam = Decimal.Parse(txtPurse.Text, CultureInfo.InvariantCulture),
                        MinBidIncrement = Decimal.Parse(txtMinBidIncrement.Text, CultureInfo.InvariantCulture),
                        MaxSquadSize = Int32.Parse(txtSquadSize.Text, CultureInfo.InvariantCulture),
                        MinSquadSize = Int32.Parse(txtMinPlayers.Text, CultureInfo.InvariantCulture),
                        TimerSeconds = Int32.Parse(ddlTimerSeconds.SelectedValue, CultureInfo.InvariantCulture),
                        TargetTeams = Int32.Parse(txtTotalTeams.Text, CultureInfo.InvariantCulture),
                        ScheduledAt = scheduledTime
                    };
                    int auctionId = AuctionDataService.CreateAuction(request);
                    Session["AuctionId"] = auctionId;
                    Response.Redirect("AuctionLobby.aspx?code=" + Server.UrlEncode(GeneratedCode));
                }
                catch (SqlException exception)
                {
                    System.Diagnostics.Trace.TraceError("Auction creation failed: {0}", exception);
                    ShowError("The auction could not be saved. Check your database connection and try again.");
                }
                catch (FormatException)
                {
                    ShowError("Enter valid numeric values for the purse, bid increment, team count, and squad sizes.");
                }
                catch (ArgumentException exception)
                {
                    ShowError(exception.Message);
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (CurrentStep > 1)
            {
                CurrentStep--;
                btnNext.Text = "Save & Proceed";
                UpdateStepVisibility();
            }
        }

        private void UpdateStepVisibility()
        {
            pnlStep1.Visible = CurrentStep == 1;
            pnlStep2.Visible = CurrentStep == 2;
            pnlStep3.Visible = CurrentStep == 3;
            pnlStep4.Visible = CurrentStep == 4;
            pnlStep5.Visible = CurrentStep == 5;

            btnBack.Visible = CurrentStep > 1;
        }

        private string GeneratedCode
        {
            get { return ViewState["GeneratedCode"] as string; }
            set { ViewState["GeneratedCode"] = value; }
        }

        private bool HasValidBudgetSettings()
        {
            decimal purse;
            decimal increment;
            if (!Decimal.TryParse(txtPurse.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out purse)
                || !Decimal.TryParse(txtMinBidIncrement.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out increment)
                || purse <= 0m
                || increment <= 0m
                || increment > purse)
            {
                ShowError("Enter a positive team purse and a bid increment no larger than the purse.");
                return false;
            }

            return true;
        }

        private bool HasValidSquadSettings()
        {
            int teams;
            int maximum;
            int minimum;
            if (!Int32.TryParse(txtTotalTeams.Text, out teams)
                || !Int32.TryParse(txtSquadSize.Text, out maximum)
                || !Int32.TryParse(txtMinPlayers.Text, out minimum)
                || teams <= 0
                || maximum <= 0
                || minimum < 0
                || minimum > maximum)
            {
                ShowError("Enter a positive team count and valid squad limits (minimum cannot exceed maximum).");
                return false;
            }

            return true;
        }

        private bool CanCreateAuction()
        {
            string role = Convert.ToString(Session["UserRole"]);
            return Session["UserId"] != null
                && (role == "Admin" || role == "Organizer" || role == "TeamOwner");
        }

        private void ShowError(string message)
        {
            litCreateError.Text = Server.HtmlEncode(message);
            pnlCreateError.Visible = true;
        }
    }
}
