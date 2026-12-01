<%@ Page Title="Bid Validation Rules - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="BidValidation.aspx.cs" Inherits="EliteAuctions.BidValidation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .validation-test-card {
            border-left: 4px solid var(--color-primary);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container section">
        <div class="text-center" style="margin-bottom: var(--space-8);">
            <span class="badge badge-primary">Mathematical Integrity</span>
            <h2 style="margin-top: 0.5rem;">Automated Bid Validation Engine</h2>
            <p class="text-muted">How Elite Auctions prevents overbidding and illegal squad configurations in real time.</p>
        </div>

        <div class="grid grid-cols-2" style="gap: var(--space-8);">
            <!-- Interactive Simulator -->
            <div class="card">
                <h3>Live Bid Constraint Tester</h3>
                <p class="text-sm text-muted">Test a proposed bid against the selected live auction's database rules and current team purse.</p>

                <div class="form-group">
                    <label class="form-label" for="<%= ddlAuctionTest.ClientID %>">Live Auction</label>
                    <asp:DropDownList ID="ddlAuctionTest" runat="server" CssClass="form-control form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="AuctionChanged" />
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= ddlPlayerTest.ClientID %>">Player on the block</label>
                    <asp:DropDownList ID="ddlPlayerTest" runat="server" CssClass="form-control form-select" />
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= ddlTeamTest.ClientID %>">Test Team</label>
                    <asp:DropDownList ID="ddlTeamTest" runat="server" CssClass="form-control form-select" />
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= txtSimulatedBid.ClientID %>">Simulated Bid Amount (₹)</label>
                    <asp:TextBox ID="txtSimulatedBid" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>

                <div class="form-group" style="margin-top: var(--space-4);">
                    <asp:Button ID="btnTestValidation" runat="server" Text="Execute Validation Check" CssClass="btn btn-primary btn-block" OnClick="btnTestValidation_Click" />
                </div>

                <asp:Panel ID="pnlValidationResult" runat="server" Visible="false" style="margin-top: var(--space-6);">
                    <div class="alert <%= IsValidBid ? "alert-success" : "alert-danger" %>">
                        <div>
                            <strong><%= IsValidBid ? "STATUS: BID APPROVED" : "STATUS: BID REJECTED" %></strong>
                            <div class="text-xs" style="margin-top: 4px;"><asp:Literal ID="litValidationExplanation" runat="server"></asp:Literal></div>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <!-- Validation Rules Breakdown -->
            <div class="flex flex-col gap-4">
                <div class="card validation-test-card">
                    <div class="flex items-center gap-2" style="margin-bottom: 0.5rem;">
                        <span class="badge badge-success">RULE 1</span>
                        <h4>Purse Minimum Reserve</h4>
                    </div>
                    <p class="text-sm text-muted">
                        A team must retain at least <code>(Minimum Squad Size - Current Squad Size - 1) × Minimum Base Price</code> in reserve to afford subsequent lots.
                    </p>
                </div>

                <div class="card validation-test-card">
                    <div class="flex items-center gap-2" style="margin-bottom: 0.5rem;">
                        <span class="badge badge-warning">RULE 2</span>
                        <h4>Roster Maximum Ceiling</h4>
                    </div>
                    <p class="text-sm text-muted">
                        Once a team reaches the selected auction's configured maximum roster size, further bids are disallowed.
                    </p>
                </div>

                <div class="card validation-test-card">
                    <div class="flex items-center gap-2" style="margin-bottom: 0.5rem;">
                        <span class="badge badge-primary">RULE 3</span>
                        <h4>Strict Increment Multiples</h4>
                    </div>
                    <p class="text-sm text-muted">
                        Each bid must meet or exceed the previous high bid plus the selected auction's configured minimum increment.
                    </p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
