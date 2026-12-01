<%@ Page Title="Auction Outcome - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="AuctionOutcome.aspx.cs" Inherits="EliteAuctions.AuctionOutcome" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .outcome-box {
            max-width: 650px;
            margin: var(--space-10) auto;
            text-align: center;
        }
        .outcome-avatar {
            width: 90px;
            height: 90px;
            border-radius: var(--radius-full);
            background: linear-gradient(135deg, var(--color-primary), var(--color-primary-dark));
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 2.5rem;
            font-weight: 800;
            margin: 0 auto var(--space-4) auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlOutcomeError" runat="server" Visible="false" CssClass="container section">
        <div class="alert alert-warning"><asp:Literal ID="litOutcomeError" runat="server" /></div>
    </asp:Panel>
    <asp:Panel ID="pnlOutcome" runat="server" Visible="false">
    <div class="container outcome-box">
        <div class="card" style="padding: var(--space-8);">
            <span class="badge <%= OutcomeStatus == "Sold" ? "badge-success" : "badge-danger" %>" style="font-size: 0.9rem; padding: 0.4rem 1rem; margin-bottom: var(--space-4);">
                HAMMER STATUS: <asp:Literal ID="litOutcomeStatus" runat="server" />
            </span>

            <div class="outcome-avatar">
                <asp:Literal ID="litAvatarInitials" runat="server" />
            </div>

            <h2><asp:Literal ID="litPlayerName" runat="server" /></h2>
            <p class="text-muted"><asp:Literal ID="litLotAndRole" runat="server" /></p>

            <div class="card card-wash" style="margin: var(--space-6) 0;">
                <div class="flex justify-between" style="margin-bottom: 8px;">
                    <span class="text-muted">Winning Franchise:</span>
                    <strong class="text-primary" style="font-size: 1.1rem;"><asp:Literal ID="litWinningFranchise" runat="server" /></strong>
                </div>
                <div class="flex justify-between" style="margin-bottom: 8px;">
                    <span class="text-muted">Final Price:</span>
                    <strong class="text-heading" style="font-size: 1.25rem;"><asp:Literal ID="litFinalPrice" runat="server"></asp:Literal></strong>
                </div>
                <div class="flex justify-between">
                    <span class="text-muted">Purse Impact:</span>
                    <span class="text-danger font-semibold"><asp:Literal ID="litPurseImpact" runat="server" /></span>
                </div>
            </div>

            <div class="flex justify-center gap-4">
                <a href="LiveAuction.aspx" class="btn btn-primary btn-lg">Next Lot on the Block</a>
                <a href="Dashboard.aspx" class="btn btn-outline btn-lg">Back to Console</a>
                <a href="Results.aspx" class="btn btn-secondary btn-lg">Full Results</a>
            </div>
        </div>
    </div>
    </asp:Panel>
</asp:Content>
