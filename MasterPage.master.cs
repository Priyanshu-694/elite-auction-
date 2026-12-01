using System;
using System.Web;
using System.Web.Security;

namespace EliteAuctions
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var currentUser = System.Web.HttpContext.Current.User;
                bool isAuthenticated = Request.IsAuthenticated || (Session["UserEmail"] != null);
                phAuthenticated.Visible = isAuthenticated;
                phAnonymous.Visible = !isAuthenticated;

                if (Session["UserName"] != null)
                {
                    litUsername.Text = HttpUtility.HtmlEncode(Session["UserName"].ToString());
                }
                else if (currentUser != null && currentUser.Identity != null && currentUser.Identity.IsAuthenticated)
                {
                    litUsername.Text = HttpUtility.HtmlEncode(currentUser.Identity.Name);
                }
                else
                {
                    litUsername.Text = string.Empty;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            var authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, "")
            {
                Expires = DateTime.Now.AddYears(-1)
            };
            Response.Cookies.Add(authCookie);

            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                var sessionCookie = new HttpCookie("ASP.NET_SessionId", "")
                {
                    Expires = DateTime.Now.AddYears(-1)
                };
                Response.Cookies.Add(sessionCookie);
            }

            Response.Redirect("~/Default.aspx", endResponse: false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
