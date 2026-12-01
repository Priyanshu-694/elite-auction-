using System;
using System.Data.SqlClient;
using System.Web.UI;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string fullName = txtFullName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string role = ddlRole.SelectedValue;

                if (txtPassword.Text.Length < 6)
                {
                    pnlAlert.Visible = true;
                    litAlertMsg.Text = "Password must contain at least 6 characters.";
                    return;
                }

                try
                {
                    int userId = AuctionDataService.RegisterUser(fullName, email, txtPassword.Text, role);
                    Session["UserEmail"] = email;
                    Session["UserName"] = fullName;
                    Session["UserRole"] = role;
                    Session["UserId"] = userId;
                    Response.Redirect("Dashboard.aspx");
                }
                catch (SqlException exception)
                {
                    System.Diagnostics.Trace.TraceError("Account registration failed: {0}", exception);
                    pnlAlert.Visible = true;
                    litAlertMsg.Text = exception.Number == 2601 || exception.Number == 2627
                        ? "An account with this email already exists."
                        : "Your account could not be saved. Check the database connection and try again.";
                }
                catch (ArgumentException exception)
                {
                    pnlAlert.Visible = true;
                    litAlertMsg.Text = Server.HtmlEncode(exception.Message);
                }
            }
        }
    }
}
