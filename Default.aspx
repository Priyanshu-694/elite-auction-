<%@ Page Title="Elite Auctions - Sports Auction Management Platform" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="EliteAuctions.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="Content/css/pages/home.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Hero Section -->
    <section class="hero-section">
        <div class="container hero-container">
            <div class="hero-content">
                <span class="badge badge-primary hero-badge">Sports Auction Management</span>
                <h1 class="hero-title">Conduct sports player auctions with real-time budget tracking</h1>
                <p class="hero-subtitle">
                    Set up tournament rules, manage team purses, and run live bidding rounds. Each bid is checked against team purse limits before being accepted.
                </p>
                <div class="hero-actions">
                    <a href="CreateAuction.aspx" class="btn btn-primary btn-lg">Create An Auction</a>
                    <a href="JoinAuction.aspx" class="btn btn-outline-white btn-lg">Join With Code</a>
                    <a href="LiveAuction.aspx" class="btn btn-secondary btn-lg">View Live Room</a>
                </div>

                <div class="hero-stats-row">
                    <div class="stat-pill">
                        <span class="stat-number"><asp:Literal ID="litSportCount" runat="server" /></span>
                        <span class="stat-label">Sports Supported</span>
                    </div>
                    <div class="stat-divider"></div>
                    <div class="stat-pill">
                        <span class="stat-number"><asp:Literal ID="litDefaultTimer" runat="server" /></span>
                        <span class="stat-label">Live Auction Timer</span>
                    </div>
                    <div class="stat-divider"></div>
                    <div class="stat-pill">
                        <span class="stat-number"><asp:Literal ID="litSamplePurse" runat="server" /></span>
                        <span class="stat-label">Live Team Purse</span>
                    </div>
                </div>
            </div>

            <div class="hero-card-preview">
                <asp:Literal ID="litLivePreviewEmpty" runat="server" Visible="false"
                    Text="<div class='card card-dark hero-bid-card'><h3>No live auction</h3><p>Create or join an auction to see live player data here.</p></div>" />
                <asp:Panel ID="pnlLivePreview" runat="server" CssClass="card card-dark hero-bid-card">
                    <div class="card-header">
                        <span class="badge badge-warning">CURRENT LOT</span>
                        <span class="text-sm text-light-muted">Lot <asp:Literal ID="litPreviewLot" runat="server" /></span>
                    </div>
                    <div class="player-spotlight">
                        <div class="player-avatar-circle"><asp:Literal ID="litPreviewInitials" runat="server" /></div>
                        <div>
                            <h3 style="margin-bottom: 2px;"><asp:Literal ID="litPreviewPlayerName" runat="server" /></h3>
                            <span class="badge badge-primary"><asp:Literal ID="litPreviewSportRole" runat="server" /></span>
                        </div>
                    </div>
                    <div class="bid-metrics-box">
                        <div class="metric">
                            <span class="metric-label">Base Price</span>
                            <span class="metric-val"><asp:Literal ID="litPreviewBasePrice" runat="server" /></span>
                        </div>
                        <div class="metric">
                            <span class="metric-label">Current Bid</span>
                            <span class="metric-val text-primary font-bold"><asp:Literal ID="litPreviewCurrentBid" runat="server" /></span>
                        </div>
                    </div>
                    <div class="bid-team-tag">
                        <span>Highest Bidder:</span>
                        <strong class="text-white"><asp:Literal ID="litPreviewWinningTeam" runat="server" /></strong>
                    </div>
                    <asp:HyperLink ID="hplLiveRoom" runat="server" CssClass="btn btn-primary btn-block" style="margin-top: 1rem;" Text="Open Live Bidding Console" />
                </asp:Panel>
            </div>
        </div>
    </section>

    <!-- Supported Sports Grid -->
    <section class="section">
        <div class="container text-center">
            <span class="badge badge-primary">Tournament Types</span>
            <h2 style="margin-top: 0.5rem; margin-bottom: 0.75rem;">Supported Sports</h2>
            <p class="text-muted" style="max-width: 600px; margin: 0 auto 3rem auto;">
                Set position categories, minimum squad counts, and salary purse limits for each sport.
            </p>

            <div class="grid grid-cols-4">
                <asp:Repeater ID="rptSports" runat="server">
                    <ItemTemplate>
                        <div class="card card-interactive sport-card">
                            <div class="sport-discipline-tag">SUPPORTED SPORT</div>
                            <h4><%#: Container.DataItem %></h4>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

    <!-- Auction Workflow / How It Works -->
    <section class="section section-subtle">
        <div class="container">
            <div class="text-center" style="margin-bottom: 3rem;">
                <span class="badge badge-primary">How It Works</span>
                <h2 style="margin-top: 0.5rem;">Auction Steps</h2>
                <p class="text-muted">How tournaments are set up and run from start to finish.</p>
            </div>

            <div class="grid grid-cols-3">
                <div class="card workflow-card">
                    <div class="workflow-step-num">01</div>
                    <h4>1. Set Up Tournament</h4>
                    <p class="text-sm text-muted">
                        Define salary caps, squad size limits, bid increments, and import the player list.
                    </p>
                </div>
                <div class="card workflow-card">
                    <div class="workflow-step-num">02</div>
                    <h4>2. Run Live Bidding</h4>
                    <p class="text-sm text-muted">
                        Teams place bids in real time. The system confirms team budget sufficiency before registering each bid.
                    </p>
                </div>
                <div class="card workflow-card">
                    <div class="workflow-step-num">03</div>
                    <h4>3. Review Final Squads</h4>
                    <p class="text-sm text-muted">
                        View finalized rosters, remaining team purse balances, and completed player sale records.
                    </p>
                </div>
            </div>
        </div>
    </section>

    <!-- Call to Action Section -->
    <section class="section section-dark text-center">
        <div class="container container-narrow">
            <h2 class="text-white" style="margin-bottom: 1rem;">Set Up Your Tournament Auction</h2>
            <p class="text-light-muted" style="margin-bottom: 2rem;">
                Configure team budgets, register participants, and start the live bidding session.
            </p>
            <div class="flex justify-center gap-4">
                <a href="CreateAuction.aspx" class="btn btn-primary btn-lg">Create Auction</a>
                <a href="About.aspx" class="btn btn-outline-white btn-lg">Read Rules &amp; Roles</a>
            </div>
        </div>
    </section>
</asp:Content>
