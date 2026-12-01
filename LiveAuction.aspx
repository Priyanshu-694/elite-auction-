<%@ Page Title="Live Auction Arena - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="LiveAuction.aspx.cs" Inherits="EliteAuctions.LiveAuction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="Content/css/pages/auction.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlLiveError" runat="server" Visible="false" CssClass="container section">
        <div class="alert alert-warning"><asp:Literal ID="litLiveError" runat="server" /></div>
    </asp:Panel>
    <div class="live-auction-container">
        <asp:Panel ID="pnlLiveContent" runat="server" Visible="false">
        <div class="container">
            <!-- Header Bar -->
            <div class="live-header-bar">
                <div class="flex items-center gap-4">
                    <span class="badge badge-danger">● LIVE HAMMER ROUND</span>
                    <h3 class="text-white" style="margin-bottom: 0;"><asp:Literal ID="litAuctionTitle" runat="server" /></h3>
                </div>

                <div class="flex items-center gap-6">
                    <div class="timer-box">
                        <span class="text-xs text-light-muted">BID TIMER SETTING:</span>
                        <span class="timer-seconds"><asp:Literal ID="litTimerSeconds" runat="server" />s</span>
                    </div>
                    <a href="BidValidation.aspx" class="btn btn-outline-white btn-sm">Inspect Validation Engine</a>
                </div>
            </div>

            <!-- Feedback Alert for Bidding Postbacks -->
            <asp:Panel ID="pnlBidAlert" runat="server" Visible="false" CssClass="alert alert-success">
                <asp:Literal ID="litBidAlertText" runat="server"></asp:Literal>
            </asp:Panel>

            <!-- 3 Column Layout -->
            <div class="live-grid">
                <!-- Left: Team Purses / Leaders -->
                <div>
                    <div class="card card-dark" style="margin-bottom: var(--space-4);">
                        <div class="card-header">
                            <h4 style="font-size: 1rem;">Franchise Purses</h4>
                            <span class="badge badge-primary"><asp:Literal ID="litTeamCount" runat="server" /> TEAMS</span>
                        </div>
                        <div class="flex flex-col gap-3">
                            <asp:Repeater ID="rptLiveTeams" runat="server">
                                <ItemTemplate>
                                    <div style="background: rgba(255,255,255,0.03); padding: 0.65rem 0.85rem; border-radius: var(--radius-md); border: 1px solid rgba(255,255,255,0.06);">
                                        <div class="flex justify-between items-center">
                                            <strong><%#: Eval("ShortName") %> · <%#: Eval("Name") %></strong>
                                            <span class="text-xs text-light-muted"><%#: Eval("PlayersCount") %>/<%#: Eval("MaxPlayers") %> Squad</span>
                                        </div>
                                        <div class="flex justify-between items-center" style="margin-top: 4px;">
                                            <span class="text-xs text-muted">Remaining:</span>
                                            <strong class="text-primary-pale"><%#: EliteAuctions.Money.Format(Eval("RemainingBudget")) %></strong>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>

                <!-- Center: Active Player & Instant Bidding Controls -->
                <div>
                    <div class="on-block-card">
                        <span class="badge badge-warning" style="margin-bottom: var(--space-4);">LOT <asp:Literal ID="litLotNumber" runat="server" /> · CURRENT LOT</span>
                        
                        <div class="on-block-avatar"><asp:Literal ID="litPlayerInitials" runat="server" /></div>
                        <h2 class="text-white" style="margin-bottom: 4px;"><asp:Literal ID="litPlayerName" runat="server" /></h2>
                        <p class="text-light-muted" style="margin-bottom: var(--space-4);"><asp:Literal ID="litPlayerSportRole" runat="server" /></p>

                        <div class="flex justify-center gap-2">
                            <span class="badge badge-dark"><asp:Literal ID="litPlayerStats" runat="server" /></span>
                        </div>

                        <!-- Current Highest Bid Display -->
                        <div class="current-bid-display">
                            <div class="text-xs text-light-muted" style="letter-spacing: 0.05em;">CURRENT HIGHEST BID</div>
                            <div class="bid-amount-large">
                                <asp:Literal ID="litCurrentBid" runat="server"></asp:Literal>
                            </div>
                            <div style="margin-top: 0.5rem;">
                                <span class="text-sm text-light-muted">Leading Team: </span>
                                <strong class="text-white" style="font-size: 1.1rem;">
                                    <asp:Literal ID="litWinningTeam" runat="server" />
                                </strong>
                            </div>
                        </div>

                        <!-- Instant Bidding Controls (Postback to Web Forms) -->
                        <div class="text-left" style="margin-top: var(--space-4);">
                            <span class="text-xs text-light-muted">BID AS TEAM:</span>
                            <asp:DropDownList ID="ddlActiveBiddingTeam" runat="server" CssClass="form-control" style="margin-top: 4px; margin-bottom: var(--space-3); background-color: var(--color-navy-alt); color: #fff;" />

                            <div class="bid-button-group">
                                <asp:Button ID="btnBidRaiseMinimum" runat="server" Text="Raise by minimum increment" CssClass="btn btn-primary btn-lg" OnClick="btnBidRaiseMinimum_Click" />
                                <asp:Button ID="btnBidRaiseDouble" runat="server" Text="Raise by double increment" CssClass="btn btn-primary btn-lg" OnClick="btnBidRaiseDouble_Click" />
                            </div>

                            <asp:Panel ID="pnlAuctioneerActions" runat="server" Visible="false"
                                CssClass="flex justify-between items-center"
                                style="margin-top: var(--space-4); padding-top: var(--space-3); border-top: 1px solid rgba(255,255,255,0.08);">
                                <span class="text-xs text-light-muted">Auctioneer Action:</span>
                                <div class="flex gap-2">
                                    <asp:Button ID="btnHammerSold" runat="server" Text="Mark as Sold" CssClass="btn btn-success btn-sm" OnClick="btnHammerSold_Click" />
                                    <asp:Button ID="btnPassUnsold" runat="server" Text="Mark as Unsold" CssClass="btn btn-danger btn-sm" OnClick="btnPassUnsold_Click" />
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </div>

                <!-- Right: Chronological Bid Stream -->
                <div>
                    <div class="card card-dark">
                        <div class="card-header">
                            <h4 style="font-size: 1rem;">Bid History</h4>
                            <span class="badge badge-success">RECORDED</span>
                        </div>

                        <div class="bid-history-list">
                            <asp:Repeater ID="rptBidHistory" runat="server">
                                <ItemTemplate>
                                    <div class="history-item <%# Convert.ToBoolean(Eval("IsWinning")) ? "winning" : "" %>">
                                        <div>
                                        <strong class="text-white"><%#: Eval("TeamName") %></strong>
                                        <div class="text-xs text-light-muted"><%#: string.Format("{0:T}", Eval("Timestamp")) %></div>
                                        </div>
                                        <div class="text-right">
                                        <div class="font-bold text-primary-pale"><%#: EliteAuctions.Money.Format(Eval("Amount")) %></div>
                                            <%# Convert.ToBoolean(Eval("IsWinning")) ? "<span class='badge badge-success' style='font-size: 9px;'>HIGHEST</span>" : "" %>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </asp:Panel>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
</asp:Content>
