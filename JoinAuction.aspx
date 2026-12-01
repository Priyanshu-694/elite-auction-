<%@ Page Title="Join Auction Room - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="JoinAuction.aspx.cs" Inherits="EliteAuctions.JoinAuction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .join-wrapper {
            max-width: 650px;
            margin: var(--space-12) auto;
        }
        .code-input {
            text-align: center;
            font-size: var(--font-2xl);
            letter-spacing: 0.25em;
            font-weight: 800;
            text-transform: uppercase;
            font-family: monospace;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container join-wrapper">
        <div class="card text-center" style="padding: var(--space-8);">
            <div class="brand-icon" style="margin: 0 auto var(--space-4) auto;">
                <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M2 9a3 3 0 0 1 0 6v2a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-2a3 3 0 0 1 0-6V7a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2z"></path></svg>
            </div>
            <h2>Join An Active Auction</h2>
            <p class="text-muted">Enter the unique tournament PIN code provided by your tournament organizer.</p>

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger" style="margin-top: var(--space-4);">
                <asp:Literal ID="litError" runat="server"></asp:Literal>
            </asp:Panel>

            <div class="form-group" style="margin-top: var(--space-6);">
                <label class="form-label text-center" for="<%= txtTeamName.ClientID %>">TEAM NAME</label>
                <asp:TextBox ID="txtTeamName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter your team name"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTeamName" runat="server" ControlToValidate="txtTeamName"
                    ErrorMessage="Team name is required" Display="Dynamic" CssClass="validator-error" />
            </div>

            <div class="form-group" style="margin-top: var(--space-6);">
                <label class="form-label text-center" for="<%= txtCode.ClientID %>">AUCTION ACCESS CODE</label>
                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control code-input" placeholder="EA-XXXXXXXX" MaxLength="20"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCode"
                    ErrorMessage="Please enter an auction access code" Display="Dynamic" CssClass="validator-error" />
            </div>

            <div class="form-group" style="margin-top: var(--space-4);">
                <asp:Button ID="btnJoin" runat="server" Text="Enter Auction Lobby" CssClass="btn btn-primary btn-block btn-lg" OnClick="btnJoin_Click" />
            </div>

            <div style="margin-top: var(--space-8); padding-top: var(--space-6); border-top: 1px solid var(--color-border);">
                <h4 style="margin-bottom: var(--space-3);">Or Explore Public Featured Rooms</h4>
                <div class="flex flex-col gap-3">
                    <asp:Repeater ID="rptFeaturedAuctions" runat="server">
                        <ItemTemplate>
                            <a href='AuctionLobby.aspx?code=<%#: Server.UrlEncode(Convert.ToString(Eval("Code"))) %>'
                                class="card card-wash flex justify-between items-center" style="padding: var(--space-3) var(--space-4); text-decoration: none;">
                                <div class="text-left">
                                    <strong style="color: var(--color-heading-text);"><%#: Eval("Title") %></strong>
                                    <div class="text-xs text-muted">Code: <%#: Eval("Code") %> · <%#: Eval("TotalTeams") %> / <%#: Eval("TargetTeams") %> Teams · <%#: Eval("Status") %></div>
                                </div>
                                <span class="badge badge-success">Join Room</span>
                            </a>
                        </ItemTemplate>
                    </asp:Repeater>
                    <asp:Literal ID="litNoFeaturedAuctions" runat="server" Visible="false"
                        Text="<p class='text-xs text-muted'>No public auctions are currently available.</p>" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
