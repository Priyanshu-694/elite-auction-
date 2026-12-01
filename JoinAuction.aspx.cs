using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class JoinAuction : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<AuctionEvent> featured = new List<AuctionEvent>();
                foreach (AuctionEvent auction in AuctionDataService.GetAuctions())
                {
                    if (auction.Status == "Lobby" || auction.Status == "Scheduled")
                    {
                        featured.Add(auction);
                    }
                }

                rptFeaturedAuctions.DataSource = featured;
                rptFeaturedAuctions.DataBind();
                litNoFeaturedAuctions.Visible = featured.Count == 0;
            }
        }

        protected void btnJoin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string code = txtCode.Text.Trim();
                int ownerId;
                if (!Int32.TryParse(Convert.ToString(Session["UserId"]), out ownerId))
                {
                pnlError.Visible = true;
                litError.Text = "Sign in before joining an auction so your team can be registered.";
                return;
                }

                if (!string.IsNullOrEmpty(code) && !String.IsNullOrWhiteSpace(txtTeamName.Text))
                {
                    try
                    {
                        AuctionEvent auction = AuctionDataService.GetAuctionByCode(code);
                    if (auction == null || (auction.Status != "Lobby" && auction.Status != "Scheduled"))
                        {
                            pnlError.Visible = true;
                            litError.Text = "That access code is invalid or the auction is not accepting participants.";
                            return;
                        }

                    int teamId = AuctionDataService.JoinAuction(auction.Id, ownerId, txtTeamName.Text.Trim());
                        Session["AuctionId"] = auction.Id;
                    Session["TeamId"] = teamId;
                        Response.Redirect("AuctionLobby.aspx?code=" + Server.UrlEncode(auction.Code));
                    }
                catch (InvalidOperationException exception)
                {
                    pnlError.Visible = true;
                    litError.Text = Server.HtmlEncode(exception.Message);
                }
                    catch (System.Data.SqlClient.SqlException exception)
                    {
                        System.Diagnostics.Trace.TraceError("Joining an auction failed: {0}", exception);
                        pnlError.Visible = true;
                        litError.Text = "The auction could not be checked. Verify the database connection and try again.";
                    }
                }
            }
        }
    }
}
