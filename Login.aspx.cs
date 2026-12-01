using System;
using System.Data.SqlClient;
using System.Web.UI;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserEmail"] != null)
                {
                    Response.Redirect("Dashboard.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;

                try
                {
                    AuctionUser user = AuctionDataService.AuthenticateUser(email, password);
                    if (user != null)
                    {
                        Session["UserEmail"] = email;
                        Session["UserName"] = user.Name;
                        Session["UserRole"] = user.Role;
                        Session["UserId"] = user.Id;
                        Response.Redirect("Dashboard.aspx");
                    }
                    else
                    {
                        pnlAlert.Visible = true;
                        litAlertMsg.Text = "The email or password is incorrect.";
                    }
                }
                catch (SqlException exception)
                {
                    System.Diagnostics.Trace.TraceError("Account sign-in failed: {0}", exception);
                    pnlAlert.Visible = true;
                    litAlertMsg.Text = "Sign-in could not reach the database. Verify the connection and try again.";
                }
            }
        }
    }
}
