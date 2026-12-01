<%@ Page Title="Franchise Teams - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Teams.aspx.cs" Inherits="EliteAuctions.Teams" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .team-grid-card {
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }
        .team-avatar-lg {
            width: 56px;
            height: 56px;
            border-radius: var(--radius-md);
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.25rem;
            font-weight: 800;
        }
        .progress-bar-bg {
            background-color: var(--color-subtle-bg);
            border-radius: var(--radius-full);
            height: 8px;
            width: 100%;
            overflow: hidden;
            margin: 6px 0;
        }
        .progress-bar-fill {
            height: 100%;
            background-color: var(--color-primary);
            border-radius: var(--radius-full);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Participating Franchises</h2>
                <p class="text-muted" style="margin-bottom: 0;">Squad composition, financial headroom, and team owners.</p>
            </div>
            <div>
                <a href="Budget.aspx" class="btn btn-outline">Analyze Purse Headroom</a>
            </div>
        </div>

        <div class="form-group" style="max-width: 420px;">
            <label class="form-label">Auction</label>
            <asp:DropDownList ID="ddlAuctionFilter" runat="server" CssClass="form-control form-select"
                AutoPostBack="true" OnSelectedIndexChanged="AuctionFilterChanged" />
        </div>

        <asp:Literal ID="litNoTeams" runat="server" Visible="false"
            Text="<div class='card analytics-empty'>No teams are registered for this selection.</div>" />

        <div class="grid grid-cols-2">
            <asp:Repeater ID="rptTeamsList" runat="server">
                <ItemTemplate>
                    <div class="card team-grid-card">
                        <div>
                            <div class="flex items-center gap-4" style="margin-bottom: var(--space-4);">
                                <div class="team-avatar-lg" style="background-color: <%# Server.HtmlAttributeEncode(Convert.ToString(Eval("LogoColor"))) %>;">
                                    <%#: Eval("ShortName") %>
                                </div>
                                <div>
                                    <h3 style="margin-bottom: 2px;"><%#: Eval("Name") %></h3>
                                    <p class="text-xs text-muted" style="margin-bottom: 0;">Franchise Owner: <strong><%#: Eval("Owner") %></strong></p>
                                </div>
                            </div>

                            <div style="margin-bottom: var(--space-4);">
                                <div class="flex justify-between text-xs">
                                    <span class="text-muted">Squad Fill:</span>
                                    <strong><%#: Eval("PlayersCount") %> / <%#: Eval("MaxPlayers") %> Athletes</strong>
                                </div>
                                <div class="progress-bar-bg">
                                    <div class="progress-bar-fill" style="width: <%# (Convert.ToDouble(Eval("PlayersCount")) / Convert.ToDouble(Eval("MaxPlayers"))) * 100 %>%;"></div>
                                </div>
                            </div>

                            <div class="card card-wash" style="padding: var(--space-3) var(--space-4);">
                                <div class="flex justify-between text-sm" style="margin-bottom: 4px;">
                                    <span class="text-muted">Total Budget:</span>
                                    <span><%#: EliteAuctions.Money.Format(Eval("TotalBudget")) %></span>
                                </div>
                                <div class="flex justify-between text-sm" style="margin-bottom: 4px;">
                                    <span class="text-muted">Spent Budget:</span>
                                    <span class="text-danger font-semibold"><%#: EliteAuctions.Money.Format(Eval("SpentBudget")) %></span>
                                </div>
                                <div class="flex justify-between text-sm">
                                    <span class="text-muted">Remaining Budget:</span>
                                    <strong class="text-success"><%#: EliteAuctions.Money.Format(Eval("RemainingBudget")) %></strong>
                                </div>
                            </div>
                        </div>

                        <div class="flex justify-between items-center" style="margin-top: var(--space-4); padding-top: var(--space-3); border-top: 1px solid var(--color-border);">
                            <span class="badge badge-success">Active In Auction</span>
                            <a href="Players.aspx" class="text-xs text-primary font-semibold">View Signed Players →</a>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
