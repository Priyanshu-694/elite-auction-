<%@ Page Title="Player Pool - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Players.aspx.cs" Inherits="EliteAuctions.Players" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .player-filter-bar {
            display: flex;
            gap: var(--space-4);
            margin-bottom: var(--space-6);
            flex-wrap: wrap;
        }
        .table-responsive {
            overflow-x: auto;
        }
        .table-custom {
            width: 100%;
            border-collapse: collapse;
            text-align: left;
        }
        .table-custom th {
            background-color: var(--color-subtle-bg);
            padding: var(--space-3) var(--space-4);
            font-size: var(--font-xs);
            text-transform: uppercase;
            color: var(--color-muted-text);
            font-weight: 600;
            border-bottom: 1px solid var(--color-border);
        }
        .table-custom td {
            padding: var(--space-4);
            border-bottom: 1px solid var(--color-border);
            font-size: var(--font-sm);
            vertical-align: middle;
        }
        .table-custom tr:hover td {
            background-color: var(--color-primary-wash);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Tournament Player Roster</h2>
                <p class="text-muted" style="margin-bottom: 0;">Verified athlete pool ready for auction lots.</p>
            </div>
            <div>
                <span class="badge badge-primary">Total Pool: <asp:Literal ID="litTotalPool" runat="server" /> Athletes</span>
            </div>
        </div>

        <!-- Filter Bar -->
        <div class="card player-filter-bar">
            <div class="form-group" style="margin-bottom: 0; min-width: 220px;">
                <label class="form-label">Auction</label>
                <asp:DropDownList ID="ddlAuctionFilter" runat="server" CssClass="form-control form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" />
            </div>
            <div class="form-group" style="margin-bottom: 0; min-width: 200px;">
                <label class="form-label">Sport Filter</label>
                <asp:DropDownList ID="ddlSportFilter" runat="server" CssClass="form-control form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" />
            </div>

            <div class="form-group" style="margin-bottom: 0; min-width: 200px;">
                <label class="form-label">Status Filter</label>
                <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-control form-select" AutoPostBack="true" OnSelectedIndexChanged="FilterChanged" />
            </div>
        </div>

        <!-- GridView of Players -->
        <div class="card table-responsive" style="padding: 0;">
            <asp:GridView ID="gvPlayers" runat="server" AutoGenerateColumns="false" CssClass="table-custom" GridLines="None"
                EmptyDataText="No players match the selected filters." EmptyDataRowStyle-CssClass="analytics-empty">
                <Columns>
                    <asp:BoundField DataField="LotOrder" HeaderText="Lot #" />
                    <asp:TemplateField HeaderText="Player Profile">
                        <ItemTemplate>
                            <div class="flex items-center gap-3">
                                <div style="width: 36px; height: 36px; border-radius: var(--radius-full); background: var(--color-primary); color: #fff; display: flex; align-items: center; justify-content: center; font-weight: 700;">
                                    <%#: Eval("Name").ToString().Substring(0, 1) %>
                                </div>
                                <div>
                                    <strong><%#: Eval("Name") %></strong>
                                    <div class="text-xs text-muted"><%#: Eval("Stats") %></div>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Sport" HeaderText="Sport" />
                    <asp:BoundField DataField="Role" HeaderText="Position / Role" />
                    <asp:TemplateField HeaderText="Base Price">
                        <ItemTemplate>
                            <%#: EliteAuctions.Money.Format(Eval("BasePrice")) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Sale / Bid Price">
                        <ItemTemplate>
                            <span class="font-bold text-primary">
                                <%#: Convert.ToDecimal(Eval("CurrentBid")) > 0 ? EliteAuctions.Money.Format(Eval("CurrentBid")) : "—" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="SoldAt" HeaderText="Sale time" DataFormatString="{0:g}" NullDisplayText="—" />
                    <asp:TemplateField HeaderText="Current Team">
                        <ItemTemplate>
                            <span class="font-semibold"><%#: Eval("CurrentTeam") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class="badge <%# Eval("Status").ToString() == "Sold" ? "badge-success" : (Eval("Status").ToString() == "On Block" ? "badge-warning" : (Eval("Status").ToString() == "Unsold" ? "badge-danger" : "badge-primary")) %>">
                                <%#: Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
