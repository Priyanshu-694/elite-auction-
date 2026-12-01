<%@ Page Title="Auction Analytics - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Analytics.aspx.cs" Inherits="EliteAuctions.Analytics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .analytics-filters {
            display: grid;
            grid-template-columns: repeat(2, minmax(160px, 1fr)) repeat(2, minmax(145px, 1fr)) auto;
            align-items: end;
            gap: var(--space-4);
            margin-bottom: var(--space-6);
        }
        .metric-bar-container {
            display: flex;
            align-items: center;
            gap: var(--space-3);
            margin-bottom: var(--space-3);
        }
        .bar-label {
            width: 180px;
            flex-shrink: 0;
            font-size: var(--font-xs);
            font-weight: 600;
        }
        .bar-bg {
            flex: 1;
            height: 16px;
            background-color: var(--color-subtle-bg);
            border-radius: var(--radius-sm);
            overflow: hidden;
        }
        .bar-fill {
            height: 100%;
            min-width: 2px;
            background: linear-gradient(90deg, var(--color-primary), var(--color-primary-light));
            border-radius: var(--radius-sm);
        }
        .bar-value {
            width: 110px;
            flex-shrink: 0;
            font-size: var(--font-xs);
            font-weight: 700;
            text-align: right;
        }
        .analytics-empty {
            padding: var(--space-4);
            color: var(--color-muted-text);
            text-align: center;
        }
        @media (max-width: 640px) {
            .analytics-filters { grid-template-columns: 1fr; }
            .bar-label { width: 125px; }
            .bar-value { width: 86px; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Auction Performance Analytics</h2>
                <p class="text-muted" style="margin-bottom: 0;">Live statistics calculated from auction, player, and team records.</p>
            </div>
            <span class="badge badge-primary">Live database</span>
        </div>

        <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlAnalytics" runat="server" Visible="false">
            <div class="card" style="margin-bottom: var(--space-6);">
                <div class="analytics-filters">
                    <div class="form-group" style="margin-bottom: 0;">
                        <asp:Label ID="lblAuction" runat="server" AssociatedControlID="ddlAuction" CssClass="form-label">Auction</asp:Label>
                        <asp:DropDownList ID="ddlAuction" runat="server" CssClass="form-control form-select"
                            AutoPostBack="true" OnSelectedIndexChanged="ddlAuction_SelectedIndexChanged" />
                    </div>
                    <div class="form-group" style="margin-bottom: 0;">
                        <asp:Label ID="lblRole" runat="server" AssociatedControlID="ddlRole" CssClass="form-label">Player category</asp:Label>
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control form-select" />
                    </div>
                    <div class="form-group" style="margin-bottom: 0;">
                        <asp:Label ID="lblStartDate" runat="server" AssociatedControlID="txtStartDate" CssClass="form-label">Sale date from</asp:Label>
                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="form-group" style="margin-bottom: 0;">
                        <asp:Label ID="lblEndDate" runat="server" AssociatedControlID="txtEndDate" CssClass="form-label">Sale date through</asp:Label>
                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <asp:Button ID="btnApplyFilters" runat="server" Text="Apply filters" CssClass="btn btn-primary"
                        OnClick="btnApplyFilters_Click" />
                </div>
                <asp:Panel ID="pnlFilterError" runat="server" Visible="false" CssClass="alert alert-danger" role="alert">
                    <asp:Literal ID="litFilterError" runat="server" />
                </asp:Panel>
                <p class="text-xs text-muted" style="margin-bottom: 0;">Date filters use recorded settlement times. Older sales without a stored settlement time are excluded from date-filtered results.</p>
            </div>

            <div class="grid grid-cols-4" style="margin-bottom: var(--space-6);">
                <div class="card">
                    <p class="text-xs text-muted">Player records in selection</p>
                    <h3><asp:Literal ID="litPlayerCount" runat="server" /></h3>
                </div>
                <div class="card">
                    <p class="text-xs text-muted">Players sold</p>
                    <h3><asp:Literal ID="litSoldCount" runat="server" /></h3>
                </div>
                <div class="card">
                    <p class="text-xs text-muted">Total auction spend</p>
                    <h3><asp:Literal ID="litTotalSpend" runat="server" /></h3>
                </div>
                <div class="card">
                    <p class="text-xs text-muted">Average sold price</p>
                    <h3><asp:Literal ID="litAverageSoldPrice" runat="server" /></h3>
                </div>
            </div>

            <div class="grid grid-cols-2">
                <div class="card">
                    <h3>Spend by player category</h3>
                    <p class="text-xs text-muted" style="margin-bottom: var(--space-4);">Total sold-player prices in the selected auction and category.</p>
                    <asp:Repeater ID="rptRoleStats" runat="server">
                        <ItemTemplate>
                            <div class="metric-bar-container">
                                <span class="bar-label"><%#: Eval("Role") %></span>
                                <div class="bar-bg" role="img" aria-label='<%#: Eval("Role") %> spend'>
                                    <div class="bar-fill" style='width: <%#: Eval("BarWidth") %>%;'></div>
                                </div>
                                <span class="bar-value text-primary"><%#: Eval("FormattedSpend") %></span>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:PlaceHolder ID="phEmptyRoles" runat="server" Visible="<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>">
                                <div class="analytics-empty">No sold-player data matches these filters.</div>
                            </asp:PlaceHolder>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>

                <div class="card">
                    <h3>Highest price escalations</h3>
                    <p class="text-xs text-muted" style="margin-bottom: var(--space-4);">Sold players with the largest increase above base price.</p>
                    <asp:Repeater ID="rptTopPlayers" runat="server">
                        <ItemTemplate>
                            <div class="card card-wash" style="padding: var(--space-3) var(--space-4); margin-bottom: var(--space-3);">
                                <div class="flex justify-between flex-wrap gap-2">
                                    <strong><%#: Eval("Name") %> <span class="text-xs text-muted">(<%#: Eval("Role") %>)</span></strong>
                                    <strong class="text-primary"><%#: Eval("FormattedSoldPrice") %></strong>
                                </div>
                                <div class="flex justify-between flex-wrap gap-2 text-xs text-muted" style="margin-top: 4px;">
                                    <span>Base: <%#: Eval("FormattedBasePrice") %></span>
                                    <span class="text-danger font-semibold">+<%#: Eval("EscalationPercent") %>%</span>
                                </div>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:PlaceHolder ID="phEmptyPlayers" runat="server" Visible="<%# ((Repeater)Container.NamingContainer).Items.Count == 0 %>">
                                <div class="analytics-empty">No sold players match these filters.</div>
                            </asp:PlaceHolder>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
