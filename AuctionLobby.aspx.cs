using System;
using System.Collections.Generic;
using System.Web.UI;
using EliteAuctions.Models;
using EliteAuctions.Services;

namespace EliteAuctions
{
    public partial class AuctionLobby : System.Web.UI.Page
    {
        private int CurrentAuctionId
        {
            get { return ViewState["CurrentAuctionId"] != null ? (int)ViewState["CurrentAuctionId"] : 0; }
            set { ViewState["CurrentAuctionId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string code = Request.QueryString["code"];
                AuctionEvent auction = !String.IsNullOrWhiteSpace(code)
                    ? AuctionDataService.GetAuctionByCode(code)
                    : null;

                int auctionId;
                if (auction == null && Session["AuctionId"] != null
                    && Int32.TryParse(Session["AuctionId"].ToString(), out auctionId))
                {
                    auction = AuctionDataService.GetAuctionById(auctionId);
                }

                if (auction == null)
                {
                    pnlLobbyError.Visible = true;
                    litLobbyError.Text = "The auction could not be found. Join it using a valid access code.";
                    pnlLobbyContent.Visible = false;
                    return;
                }

                CurrentAuctionId = auction.Id;
                Session["AuctionId"] = auction.Id;
                litTournamentName.Text = Server.HtmlEncode(auction.Title);
                litLobbyCode.Text = Server.HtmlEncode(auction.Code);
                litOrganizer.Text = Server.HtmlEncode(auction.Organizer);
                litAuctionStatus.Text = Server.HtmlEncode(auction.Status);

                List<Team> teams = AuctionDataService.GetTeams(auction.Id);
                rptTeams.DataSource = teams;
                rptTeams.DataBind();
                litTeamCount.Text = teams.Count.ToString();
                litTargetTeamCount.Text = auction.TargetTeams.ToString();

                List<Player> players = AuctionDataService.GetPlayers(auction.Id, null, null);
                decimal minimumBasePrice = 0m;
                foreach (Player player in players)
                {
                    if (minimumBasePrice == 0m || player.BasePrice < minimumBasePrice)
                    {
                        minimumBasePrice = player.BasePrice;
                    }
                }

                litTotalRegisteredPlayers.Text = players.Count.ToString();
                litMaxSquadSize.Text = auction.MaxSquadSize.ToString();
                litMinSquadSize.Text = auction.MinSquadSize.ToString();
                litTimerSeconds.Text = auction.TimerSeconds.ToString();
                litMinimumBasePrice.Text = Money.Format(minimumBasePrice);
                litPursePerTeam.Text = Money.Format(auction.PursePerTeam);
                litTotalPurse.Text = Money.Format(auction.PursePerTeam * auction.TargetTeams);
                int currentUserId;
                bool canManageAuction = Session["UserRole"] != null
                    && Session["UserRole"].ToString() == "Admin";
                if (!canManageAuction && Int32.TryParse(Convert.ToString(Session["UserId"]), out currentUserId))
                {
                    canManageAuction = currentUserId == auction.OrganizerId;
                }

                btnLaunchAuction.Visible = canManageAuction
                    && (auction.Status == "Lobby" || auction.Status == "Scheduled");
                btnStartAuction.Visible = btnLaunchAuction.Visible;
                hplLiveArena.Visible = auction.Status == "Live";
                hplLiveArena.NavigateUrl = "LiveAuction.aspx?auction=" + auction.Id;
                pnlLobbyContent.Visible = true;
            }
        }

        protected void btnLaunchAuction_Click(object sender, EventArgs e)
        {
            if (CurrentAuctionId <= 0)
            {
                return;
            }

            AuctionEvent auction = AuctionDataService.GetAuctionById(CurrentAuctionId);
            int currentUserId;
            bool canManageAuction = auction != null
                && Session["UserRole"] != null
                && Session["UserRole"].ToString() == "Admin";
            if (auction != null && !canManageAuction
                && Int32.TryParse(Convert.ToString(Session["UserId"]), out currentUserId))
            {
                canManageAuction = currentUserId == auction.OrganizerId;
            }

            if (!canManageAuction)
            {
                pnlLobbyError.Visible = true;
                litLobbyError.Text = "Only the auction organizer or an administrator can launch this auction.";
                pnlLobbyContent.Visible = false;
                return;
            }

            try
            {
                int actorId;
                bool actingAsAdministrator = Convert.ToString(Session["UserRole"]) == "Admin";
                if (!Int32.TryParse(Convert.ToString(Session["UserId"]), out actorId))
                {
                    pnlLobbyError.Visible = true;
                    litLobbyError.Text = "Sign in before launching the auction.";
                    pnlLobbyContent.Visible = true;
                    return;
                }

                AuctionDataService.SetAuctionStatus(CurrentAuctionId, "Live", actorId, actingAsAdministrator);
                Session["AuctionId"] = CurrentAuctionId;
                Response.Redirect("LiveAuction.aspx?auction=" + CurrentAuctionId);
            }
            catch (InvalidOperationException exception)
            {
                pnlLobbyError.Visible = true;
                litLobbyError.Text = Server.HtmlEncode(exception.Message);
                pnlLobbyContent.Visible = true;
            }
        }
    }
}
