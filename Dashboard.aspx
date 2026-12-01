<%@ Page Title="Management Console - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="EliteAuctions.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .kpi-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: var(--space-4);
            margin-bottom: var(--space-8);
        }
        .kpi-card {
            padding: var(--space-5);
            border-left: 4px solid var(--color-primary);
        }
        .kpi-value {
            font-size: var(--font-3xl);
            font-weight: 800;
            color: var(--color-heading-text);
            margin-top: 4px;
        }
        .kpi-label {
            font-size: var(--font-xs);
            text-transform: uppercase;
            color: var(--color-muted-text);
            font-weight: 600;
        }
        @media (max-width: 900px) {
            .kpi-grid { grid-template-columns: repeat(2, 1fr); }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <!-- Title and Quick Action Bar -->
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Tournament Overview</h2>
                <p class="text-muted" style="margin-bottom: 0;">Summary of active auctions, registered teams, and purse balances.</p>
            </div>
            <div class="flex gap-3">
                <a href="LiveAuction.aspx" class="btn btn-primary">Go to Live Auction</a>
                <a href="CreateAuction.aspx" class="btn btn-outline">New Auction</a>
            </div>
        </div>

        <!-- KPI Metrics Summary -->
        <div class="kpi-grid">
            <div class="card kpi-card">
                <div class="kpi-label">Active Auctions</div>
                <div class="kpi-value text-primary"><asp:Literal ID="litActiveAuctionCount" runat="server" /> Active</div>
                <div class="text-xs text-muted" style="margin-top: 4px;"><asp:Literal ID="litScheduledAuctionCount" runat="server" /> scheduled or in lobby</div>
            </div>
            <div class="card kpi-card" style="border-left-color: var(--color-success);">
                <div class="kpi-label">Players Registered</div>
                <div class="kpi-value text-success"><asp:Literal ID="litPlayerCount" runat="server" /></div>
                <div class="text-xs text-muted" style="margin-top: 4px;">Across <asp:Literal ID="litSportCount" runat="server" /> sports</div>
            </div>
            <div class="card kpi-card" style="border-left-color: var(--color-warning);">
                <div class="kpi-label">Total Spent Purse</div>
                <div class="kpi-value text-warning"><asp:Literal ID="litTotalSpent" runat="server" /></div>
                <div class="text-xs text-muted" style="margin-top: 4px;">Out of <asp:Literal ID="litTotalBudget" runat="server" /> total budget</div>
            </div>
            <div class="card kpi-card" style="border-left-color: #8B5CF6;">
                <div class="kpi-label">Registered Teams</div>
                <div class="kpi-value" style="color: #8B5CF6;"><asp:Literal ID="litTeamCount" runat="server" /> Teams</div>
                <div class="text-xs text-muted" style="margin-top: 4px;">Across all auctions</div>
            </div>
        </div>

        <div class="grid grid-cols-3">
            <!-- Left 2 Cols: Tournaments & Teams Overview -->
            <div style="grid-column: span 2;">
                <!-- Tournaments List -->
                <div class="card" style="margin-bottom: var(--space-6);">
                    <div class="card-header">
                        <h4>Tournaments</h4>
                        <a href="CreateAuction.aspx" class="text-xs text-primary font-semibold">+ Create New</a>
                    </div>

                    <asp:Repeater ID="rptTournaments" runat="server">
                        <ItemTemplate>
                            <div class="flex justify-between items-center" style="padding: var(--space-3) 0; border-bottom: 1px solid var(--color-border);">
                                <div>
                                    <strong><%#: Eval("Title") %></strong>
                                    <div class="text-xs text-muted">Code: <%#: Eval("Code") %> · Sport: <%#: Eval("Sport") %> · Organizer: <%#: Eval("Organizer") %></div>
                                </div>
                                <div class="flex items-center gap-3">
                                    <span class="badge <%# Eval("Status").ToString() == "Live" ? "badge-danger" : (Eval("Status").ToString() == "Scheduled" ? "badge-warning" : "badge-success") %>">
                                        <%#: Eval("Status") %>
                                    </span>
                                    <a href='<%#: "AuctionLobby.aspx?code=" + Server.UrlEncode(Convert.ToString(Eval("Code"))) %>' class="btn btn-outline btn-sm">Lobby</a>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- Team Cap Breakdown -->
                <div class="card">
                    <div class="card-header">
                        <h4>Team Purses & Squad Status</h4>
                        <a href="Budget.aspx" class="text-xs text-primary font-semibold">View Budget Details →</a>
                    </div>

                    <asp:Repeater ID="rptDashboardTeams" runat="server">
                        <ItemTemplate>
                            <div class="flex justify-between items-center" style="padding: var(--space-3) 0; border-bottom: 1px solid var(--color-border);">
                                <div class="flex items-center gap-3">
                                    <div style="width: 32px; height: 32px; border-radius: var(--radius-sm); background-color: <%# Server.HtmlAttributeEncode(Convert.ToString(Eval("LogoColor"))) %>; color: #fff; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: 11px;">
                                        <%#: Eval("ShortName") %>
                                    </div>
                                    <div>
                                        <strong><%#: Eval("Name") %></strong>
                                        <div class="text-xs text-muted">Squad: <%#: Eval("PlayersCount") %> / <%#: Eval("MaxPlayers") %></div>
                                    </div>
                                </div>
                                <div class="text-right">
                                    <strong class="text-primary"><%#: EliteAuctions.Money.Format(Eval("RemainingBudget")) %></strong>
                                    <div class="text-xs text-muted">Spent: <%#: EliteAuctions.Money.Format(Eval("SpentBudget")) %></div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

            <!-- Right Col: Quick Actions & Live Stream Link -->
            <div>
                <div class="card card-dark" style="margin-bottom: var(--space-6);">
                    <div class="card-header">
                        <h4 style="font-size: 1rem;"><asp:Literal ID="litLiveAuctionTitle" runat="server" /></h4>
                        <span class="badge badge-danger"><asp:Literal ID="litLiveAuctionStatus" runat="server" /></span>
                    </div>
                    <p class="text-xs text-light-muted"><asp:Literal ID="litLiveAuctionDescription" runat="server" /></p>
                    <asp:HyperLink ID="hplLiveAuction" runat="server" CssClass="btn btn-primary btn-block" style="margin-top: 1rem;" Text="Go to Live Auction" />
                    <asp:HyperLink ID="hplAuctionLobby" runat="server" CssClass="btn btn-primary btn-block" style="margin-top: 1rem;" Text="Open Auction Lobby" />
                </div>

                <div class="card">
                    <div class="card-header">
                        <h4>Console Shortcuts</h4>
                    </div>
                    <div class="flex flex-col gap-2">
                        <a href="Players.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">Player Database</a>
                        <a href="Teams.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">Team Management</a>
                        <a href="Budget.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">Budget & Purse Inspector</a>
                        <a href="Analytics.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">Bidding Analytics</a>
                        <a href="Results.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">Auction Results</a>
                        <a href="Admin.aspx" class="btn btn-outline btn-block" style="justify-content: flex-start;">System Admin Console</a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
