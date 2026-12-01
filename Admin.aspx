<%@ Page Title="Admin Console - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="EliteAuctions.Admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .admin-section-card {
            border-top: 4px solid var(--color-primary);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="flex justify-between items-center flex-wrap gap-4" style="margin-bottom: var(--space-6);">
            <div>
                <h2>System Administration Console</h2>
                <p class="text-muted" style="margin-bottom: 0;">Platform governance, tournament rules, and live emergency overrides.</p>
            </div>
            <div>
                <span class="badge badge-danger">ROOT PRIVILEGES ACTIVE</span>
            </div>
        </div>

        <asp:Panel ID="pnlAdminAlert" runat="server" Visible="false" CssClass="alert alert-success">
            <asp:Literal ID="litAdminAlert" runat="server"></asp:Literal>
        </asp:Panel>

        <div class="grid grid-cols-3">
            <!-- Left 2 Cols: Management Actions -->
            <div style="grid-column: span 2;">
                <!-- Fast Player Lot Insertion -->
                <div class="card admin-section-card" style="margin-bottom: var(--space-6);">
                    <h4>Add New Player to Auction Pool</h4>
                    <p class="text-xs text-muted" style="margin-bottom: var(--space-4);">The player is saved to the selected auction and inherits its sport.</p>

                    <div class="grid grid-cols-2">
                        <div class="form-group">
                            <label class="form-label" for="<%= ddlAdminAuction.ClientID %>">Auction</label>
                            <asp:DropDownList ID="ddlAdminAuction" runat="server" CssClass="form-control form-select" />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="<%= txtNewPlayerName.ClientID %>">Player Full Name</label>
                            <asp:TextBox ID="txtNewPlayerName" runat="server" CssClass="form-control" placeholder="e.g. Samuel Vance"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="<%= txtNewRole.ClientID %>">Tactical Position / Role</label>
                            <asp:TextBox ID="txtNewRole" runat="server" CssClass="form-control" placeholder="e.g. Pace Bowler"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="<%= txtNewBasePrice.ClientID %>">Base Reserve Price (₹)</label>
                            <asp:TextBox ID="txtNewBasePrice" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                    </div>

                    <div style="margin-top: var(--space-4);">
                        <asp:Button ID="btnInsertPlayer" runat="server" Text="Register & Add to Lot Queue" CssClass="btn btn-primary" OnClick="btnInsertPlayer_Click" />
                    </div>
                </div>

                <!-- Emergency Hammer Controls -->
                <div class="card admin-section-card">
                    <h4>Emergency Tournament Overrides</h4>
                    <p class="text-xs text-muted" style="margin-bottom: var(--space-4);">These actions update the selected auction and its active bid record.</p>

                    <div class="flex gap-3 flex-wrap">
                        <asp:Button ID="btnPauseAuction" runat="server" Text="Pause Bidding" CssClass="btn btn-warning" OnClick="btnEmergencyAction_Click" />
                        <asp:Button ID="btnResumeAuction" runat="server" Text="Resume Bidding" CssClass="btn btn-success" OnClick="btnEmergencyAction_Click" />
                        <asp:Button ID="btnResetCurrentLot" runat="server" Text="Reset Current Lot Bids" CssClass="btn btn-danger" OnClick="btnEmergencyAction_Click" />
                    </div>
                </div>
            </div>

            <!-- Right Col: System Telemetry -->
            <div>
                <div class="card card-dark" style="margin-bottom: var(--space-6);">
                    <div class="card-header">
                        <h4 style="font-size: 1rem;">System Telemetry</h4>
                        <span class="badge badge-success">DATABASE CONNECTED</span>
                    </div>
                    <div class="flex flex-col gap-3 text-xs text-light-muted">
                        <div class="flex justify-between">
                            <span>Target Framework:</span>
                            <strong class="text-white">.NET Framework 4.8.1</strong>
                        </div>
                        <div class="flex justify-between">
                            <span>Web Server Architecture:</span>
                            <strong class="text-white">ASP.NET Web Forms</strong>
                        </div>
                        <div class="flex justify-between">
                            <span>Session Provider:</span>
                            <strong class="text-white">InProc</strong>
                        </div>
                        <div class="flex justify-between">
                            <span>Active Auctions:</span>
                            <strong class="text-white"><asp:Literal ID="litAdminActiveAuctions" runat="server" /></strong>
                        </div>
                        <div class="flex justify-between">
                            <span>Registered Teams:</span>
                            <strong class="text-white"><asp:Literal ID="litAdminTeamCount" runat="server" /></strong>
                        </div>
                        <div class="flex justify-between">
                            <span>Player Records:</span>
                            <strong class="text-white"><asp:Literal ID="litAdminPlayerCount" runat="server" /></strong>
                        </div>
                    </div>
                </div>

                <div class="card">
                    <h4>Security & Audit Log</h4>
                    <p class="text-xs text-muted" style="margin-bottom: var(--space-3);">Most recent bids recorded in the database.</p>
                    <div class="text-xs text-muted" style="line-height: 1.8;">
                        <asp:Repeater ID="rptAdminBids" runat="server">
                            <ItemTemplate>
                                <div><strong><%#: Eval("TeamName") %></strong> bid <%#: EliteAuctions.Money.Format(Eval("Amount")) %> on <%#: Eval("PlayerName") %>.</div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Literal ID="litNoAdminBids" runat="server" Visible="false"
                            Text="No bid records yet." />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
