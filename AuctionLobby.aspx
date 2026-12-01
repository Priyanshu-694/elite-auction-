<%@ Page Title="Auction Lobby - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="AuctionLobby.aspx.cs" Inherits="EliteAuctions.AuctionLobby" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .lobby-hero {
            background-color: var(--color-navy-base);
            color: var(--color-white);
            padding: var(--space-8) 0;
            margin-bottom: var(--space-8);
        }
        .team-pill {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: var(--space-3) var(--space-4);
            border-radius: var(--radius-md);
            background-color: var(--color-subtle-bg);
            border: 1px solid var(--color-border);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlLobbyError" runat="server" Visible="false" CssClass="container section">
        <div class="alert alert-danger"><asp:Literal ID="litLobbyError" runat="server" /></div>
    </asp:Panel>
    <asp:Panel ID="pnlLobbyContent" runat="server">
    <div class="lobby-hero">
        <div class="container">
            <div class="flex justify-between items-center flex-wrap gap-4">
                <div>
                    <span class="badge badge-warning" style="margin-bottom: 0.5rem;">STATUS: <asp:Literal ID="litAuctionStatus" runat="server" /></span>
                    <h2 class="text-white" style="margin-bottom: 4px;">
                        <asp:Literal ID="litTournamentName" runat="server" />
                    </h2>
                    <p class="text-light-muted" style="margin-bottom: 0;">
                        Lobby Code: <strong class="text-white"><asp:Literal ID="litLobbyCode" runat="server" /></strong> · Organized by: <asp:Literal ID="litOrganizer" runat="server" />
                    </p>
                </div>

                <div class="flex gap-3">
                    <asp:Button ID="btnLaunchAuction" runat="server" Text="Launch Live Arena" CssClass="btn btn-primary btn-lg" OnClick="btnLaunchAuction_Click" />
                    <asp:HyperLink ID="hplLiveArena" runat="server" CssClass="btn btn-primary btn-lg" Text="Open Live Arena" />
                    <a href="JoinAuction.aspx" class="btn btn-outline-white">Leave Lobby</a>
                </div>
            </div>
        </div>
    </div>

    <div class="container">
        <div class="grid grid-cols-3">
            <!-- Left 2 Cols: Connected Teams & Status -->
            <div style="grid-column: span 2;">
                <div class="card" style="margin-bottom: var(--space-6);">
                    <div class="card-header">
                        <h4>Registered Franchise Delegations (<asp:Literal ID="litTeamCount" runat="server" />/<asp:Literal ID="litTargetTeamCount" runat="server" />)</h4>
                        <span class="badge badge-success">Teams loaded from database</span>
                    </div>

                    <div class="flex flex-col gap-3">
                        <asp:Repeater ID="rptTeams" runat="server">
                            <ItemTemplate>
                                <div class="team-pill">
                                    <div class="flex items-center gap-3">
                                        <div style="width: 36px; height: 36px; border-radius: var(--radius-md); background-color: <%# Server.HtmlAttributeEncode(Convert.ToString(Eval("LogoColor"))) %>; color: #fff; display: flex; align-items: center; justify-content: center; font-weight: 700;">
                                            <%#: Eval("ShortName") %>
                                        </div>
                                        <div>
                                            <strong><%#: Eval("Name") %></strong>
                                            <div class="text-xs text-muted">Owner: <%#: Eval("Owner") %></div>
                                        </div>
                                    </div>
                                    <div class="flex items-center gap-4">
                                        <div class="text-right">
                                            <div class="text-xs text-muted">Remaining Purse</div>
                                            <strong class="text-primary"><%#: EliteAuctions.Money.Format(Eval("RemainingBudget")) %></strong>
                                        </div>
                                        <span class="badge badge-success">READY</span>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <!-- Rules for this lobby -->
                <div class="card">
                    <h4>Tournament Auction Ground Rules</h4>
                    <ul class="text-sm text-muted" style="margin-top: 1rem; line-height: 1.8; list-style: disc; padding-left: 1.25rem;">
                        <li>The configured bidding timer is <strong><asp:Literal ID="litTimerSeconds" runat="server" /> seconds</strong> per lot; the auctioneer settles each lot manually.</li>
                        <li>Teams cannot bid if remaining purse drops below <strong>minimum player reserve quota</strong>.</li>
                        <li>Sold and unsold outcomes, winning bids, and purse changes are recorded in the database.</li>
                    </ul>
                </div>
            </div>

            <!-- Right Col: Room Specs -->
            <div>
                <div class="card card-wash" style="margin-bottom: var(--space-6);">
                    <div class="card-header">
                        <h4>Room Specifications</h4>
                        <span class="badge badge-primary">Details</span>
                    </div>
                    <div class="flex flex-col gap-3 text-sm">
                        <div class="flex justify-between">
                            <span class="text-muted">Total Registered Players:</span>
                            <strong><asp:Literal ID="litTotalRegisteredPlayers" runat="server" /> Players</strong>
                        </div>
                        <div class="flex justify-between">
                            <span class="text-muted">Max Squad Size:</span>
                            <strong><asp:Literal ID="litMaxSquadSize" runat="server" /> Players</strong>
                        </div>
                        <div class="flex justify-between">
                            <span class="text-muted">Min Squad Size:</span>
                            <strong><asp:Literal ID="litMinSquadSize" runat="server" /> Players</strong>
                        </div>
                        <div class="flex justify-between">
                            <span class="text-muted">Base Price Floor:</span>
                            <strong><asp:Literal ID="litMinimumBasePrice" runat="server" /></strong>
                        </div>
                        <div class="flex justify-between">
                            <span class="text-muted">Purse Per Team:</span>
                            <strong class="text-primary"><asp:Literal ID="litPursePerTeam" runat="server" /></strong>
                        </div>
                        <div class="flex justify-between">
                            <span class="text-muted">Total Planned Purse:</span>
                            <strong class="text-primary"><asp:Literal ID="litTotalPurse" runat="server" /></strong>
                        </div>
                    </div>
                </div>

                <div class="card text-center">
                    <span class="badge badge-warning" style="margin-bottom: 0.5rem;">Organizer Action</span>
                    <h4>Ready to Begin?</h4>
                    <p class="text-sm text-muted">Start the live auction after at least one team and player have been registered.</p>
                    <asp:Button ID="btnStartAuction" runat="server" Text="Start Live Auction" CssClass="btn btn-primary btn-block" OnClick="btnLaunchAuction_Click" />
                </div>
            </div>
        </div>
    </div>
    </asp:Panel>
</asp:Content>
