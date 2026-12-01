using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace EliteAuctions
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e) => ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            if (exception == null)
            {
                return;
            }

            Exception rootException = exception.GetBaseException();
            bool databaseError = rootException is SqlException
                || rootException is ConfigurationErrorsException;
            System.Diagnostics.Trace.TraceError("Unhandled application error: {0}", exception);

            Response.Clear();
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
            Response.ContentType = "text/html";
            string message = databaseError
                ? "The database request could not be completed. Verify the SQL Server connection and database setup."
                : "The request could not be completed. The error has been logged.";
            Response.Write(
                "<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>Request error</title></head>" +
                "<body><main><h1>Request error</h1><p>" + HttpUtility.HtmlEncode(message) +
                "</p><p><a href=\"Default.aspx\">Return to Elite Auctions</a></p></main></body></html>");
            Server.ClearError();
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }


    }
}