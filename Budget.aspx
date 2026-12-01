<%@ Page Title="Budget Management - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Budget.aspx.cs" Inherits="EliteAuctions.Budget" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .table-custom {
            width: 100%;
            border-collapse: collapse;
        }
        .table-custom th {
            background-color: var(--color-subtle-bg);
            padding: var(--space-3) var(--space-4);
            font-size: var(--font-xs);
            text-transform: uppercase;
            color: var(--color-muted-text);
            font-weight: 600;
            border-bottom: 1px solid var(--color-border);
            text-align: left;
        }
        .table-custom td {
            padding: var(--space-4);
            border-bottom: 1px solid var(--color-border);
            font-size: var(--font-sm);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Purse & Financial Health</h2>
                <p class="text-muted" style="margin-bottom: 0;">Audit real-time purse commitments, spent amounts, and reserve funds.</p>
            </div>
            <div>
                <a href="LiveAuction.aspx" class="btn btn-primary">Return to Live Auction</a>
            </div>
        </div>

        <div class="form-group" style="max-width: 420px;">
            <label class="form-label">Auction</label>
            <asp:DropDownList ID="ddlAuctionFilter" runat="server" CssClass="form-control form-select"
                AutoPostBack="true" OnSelectedIndexChanged="AuctionFilterChanged" />
        </div>

        <div class="grid grid-cols-3" style="margin-bottom: var(--space-8);">
            <div class="card card-wash">
                <span class="text-xs text-muted font-semibold">TOTAL PURSE CAP</span>
                <div class="font-bold text-primary" style="font-size: 2rem; margin-top: 4px;"><asp:Literal ID="litTotalPurse" runat="server" /></div>
                <span class="text-xs text-muted">Across <asp:Literal ID="litTeamCount" runat="server" /> participating franchises</span>
            </div>
            <div class="card card-wash">
                <span class="text-xs text-muted font-semibold">COMMITTED / EXPENDED</span>
                <div class="font-bold text-danger" style="font-size: 2rem; margin-top: 4px;"><asp:Literal ID="litSpentPurse" runat="server" /></div>
                <span class="text-xs text-muted"><asp:Literal ID="litSpentPercent" runat="server" /> of total purse consumed</span>
            </div>
            <div class="card card-wash">
                <span class="text-xs text-muted font-semibold">AVAILABLE PURSE RESERVES</span>
                <div class="font-bold text-success" style="font-size: 2rem; margin-top: 4px;"><asp:Literal ID="litRemainingPurse" runat="server" /></div>
                <span class="text-xs text-muted">Liquid funds for remaining lots</span>
            </div>
        </div>

        <div class="card" style="padding: 0; overflow-x: auto;">
            <asp:GridView ID="gvBudget" runat="server" AutoGenerateColumns="false" CssClass="table-custom" GridLines="None">
                <Columns>
                    <asp:TemplateField HeaderText="Franchise">
                        <ItemTemplate>
                            <strong><%#: Eval("Name") %></strong>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Owner" HeaderText="Team Owner" />
                    <asp:TemplateField HeaderText="Purse Cap">
                        <ItemTemplate>
                            <%#: EliteAuctions.Money.Format(Eval("TotalBudget")) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Spent To Date">
                        <ItemTemplate>
                            <span class="text-danger font-semibold"><%#: EliteAuctions.Money.Format(Eval("SpentBudget")) %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Remaining Purse">
                        <ItemTemplate>
                            <span class="text-success font-bold"><%#: EliteAuctions.Money.Format(Eval("RemainingBudget")) %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Current Squad">
                        <ItemTemplate>
                            <%#: Eval("PlayersCount") %> / <%#: Eval("MaxPlayers") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Avg Spent / Player">
                        <ItemTemplate>
                            <%#: EliteAuctions.Money.Format(Convert.ToDecimal(Eval("SpentBudget")) / (Convert.ToInt32(Eval("PlayersCount")) > 0 ? Convert.ToInt32(Eval("PlayersCount")) : 1)) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
