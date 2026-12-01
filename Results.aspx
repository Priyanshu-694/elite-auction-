<%@ Page Title="Final Results - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Results.aspx.cs" Inherits="EliteAuctions.Results" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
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
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>Tournament Outcome Ledger</h2>
                <p class="text-muted" style="margin-bottom: 0;">Certified results of completed player allocations.</p>
            </div>
            <div>
                <asp:Button ID="btnExportLedger" runat="server" Text="Export CSV" CssClass="btn btn-outline" OnClick="btnExportLedger_Click" />
            </div>
        </div>

        <div class="form-group" style="max-width: 420px;">
            <label class="form-label">Auction</label>
            <asp:DropDownList ID="ddlAuctionFilter" runat="server" CssClass="form-control form-select"
                AutoPostBack="true" OnSelectedIndexChanged="AuctionFilterChanged" />
        </div>

        <div class="card" style="padding: 0; overflow-x: auto;">
            <asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="false" CssClass="table-custom" GridLines="None"
                EmptyDataText="No completed player results match this auction.">
                <Columns>
                    <asp:BoundField DataField="LotOrder" HeaderText="Lot #" />
                    <asp:BoundField DataField="Name" HeaderText="Player" />
                    <asp:BoundField DataField="Sport" HeaderText="Sport" />
                    <asp:BoundField DataField="Role" HeaderText="Role" />
                    <asp:TemplateField HeaderText="Reserve Base">
                        <ItemTemplate>
                            <%#: EliteAuctions.Money.Format(Eval("BasePrice")) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Hammer Price">
                        <ItemTemplate>
                            <span class="font-bold text-primary">
                                <%#: Convert.ToDecimal(Eval("CurrentBid")) > 0 ? EliteAuctions.Money.Format(Eval("CurrentBid")) : "Unsold" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CurrentTeam" HeaderText="Awarded Franchise" />
                    <asp:BoundField DataField="SoldAt" HeaderText="Sale time" DataFormatString="{0:g}" NullDisplayText="—" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class="badge <%# Eval("Status").ToString() == "Sold" ? "badge-success" : (Eval("Status").ToString() == "Unsold" ? "badge-danger" : "badge-primary") %>">
                                <%#: Eval("Status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
