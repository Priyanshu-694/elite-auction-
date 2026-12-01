<%@ Page Title="About Platform - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="EliteAuctions.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .about-header {
            background-color: var(--color-navy-base);
            color: var(--color-white);
            padding: var(--space-12) 0;
            text-align: center;
        }
        .concept-card {
            height: 100%;
            display: flex;
            flex-direction: column;
        }
        .concept-icon {
            font-size: 2rem;
            margin-bottom: var(--space-3);
            display: inline-block;
        }
        .role-badge-list {
            display: flex;
            flex-wrap: wrap;
            gap: var(--space-2);
            margin-top: var(--space-3);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header banner -->
    <div class="about-header">
        <div class="container container-narrow">
            <span class="badge badge-primary">Platform Overview</span>
            <h1 class="text-white" style="margin-top: 0.5rem;">How Elite Auctions Works</h1>
            <p class="text-light-muted">
                Elite Auctions is a web application for organizing and running player auctions for sports tournaments. It enforces salary caps, squad quotas, and bid increments during live bidding.
            </p>
        </div>
    </div>

    <!-- Objectives, Problem, Solution Grid -->
    <div class="section">
        <div class="container">
            <div class="grid grid-cols-3">
                <div class="card concept-card">
                    <span class="badge badge-primary" style="margin-bottom: var(--space-3); align-self: flex-start;">PURPOSE</span>
                    <h3>Objectives</h3>
                    <p class="text-sm text-muted">
                        Provide tournament organizers with a structured system where teams bid under clearly enforced financial and squad limits.
                    </p>
                    <ul class="text-sm text-muted" style="margin-top: 0.5rem; list-style: disc; padding-left: 1.25rem;">
                        <li>Enforce team salary caps</li>
                        <li>Maintain required squad size minimums</li>
                        <li>Record every bid chronologically</li>
                    </ul>
                </div>

                <div class="card concept-card">
                    <span class="badge badge-warning" style="margin-bottom: var(--space-3); align-self: flex-start;">CHALLENGES</span>
                    <h3>Common Auction Issues</h3>
                    <p class="text-sm text-muted">
                        Manual paper records and spreadsheets often lead to miscalculated budgets, accidental overbidding, and mismatched roster numbers.
                    </p>
                    <ul class="text-sm text-muted" style="margin-top: 0.5rem; list-style: disc; padding-left: 1.25rem;">
                        <li>Teams exceeding total purse limits</li>
                        <li>Failure to reserve funds for remaining slots</li>
                        <li>Disputes over bid sequence and timings</li>
                    </ul>
                </div>

                <div class="card concept-card">
                    <span class="badge badge-success" style="margin-bottom: var(--space-3); align-self: flex-start;">CONTROLS</span>
                    <h3>Automated Rules</h3>
                    <p class="text-sm text-muted">
                        The application checks every bid against the team's remaining budget and remaining mandatory squad slots before the bid is registered.
                    </p>
                    <ul class="text-sm text-muted" style="margin-top: 0.5rem; list-style: disc; padding-left: 1.25rem;">
                        <li>Minimum reserve budget checks</li>
                        <li>Standardized bid increments</li>
                        <li>Detailed ledger export after completion</li>
                    </ul>
                </div>
            </div>
        </div>
    </div>

    <!-- User Roles & Capabilities -->
    <div class="section section-subtle">
        <div class="container">
            <div class="text-center" style="margin-bottom: 2.5rem;">
                <span class="badge badge-primary">Permissions</span>
                <h2>User Roles</h2>
                <p class="text-muted">Access permissions based on user responsibilities in the tournament.</p>
            </div>

            <div class="grid grid-cols-3">
                <div class="card">
                    <div class="card-header">
                        <h4>Tournament Organizer</h4>
                        <span class="badge badge-primary">Admin</span>
                    </div>
                    <p class="text-sm text-muted">
                        Configures rules, manages player lists, controls round transitions, pauses the timer, and confirms final sales.
                    </p>
                    <div class="role-badge-list">
                        <span class="badge badge-dark">Start/Pause Round</span>
                        <span class="badge badge-dark">Confirm Outcome</span>
                        <span class="badge badge-dark">Export Results</span>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header">
                        <h4>Franchise Owner / Captain</h4>
                        <span class="badge badge-success">Team</span>
                    </div>
                    <p class="text-sm text-muted">
                        Views active lots, tracks current purse balances, places bids within allowed limits, and monitors roster composition.
                    </p>
                    <div class="role-badge-list">
                        <span class="badge badge-dark">Place Bid</span>
                        <span class="badge badge-dark">Purse Tracking</span>
                        <span class="badge badge-dark">Roster View</span>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header">
                        <h4>Spectator / Player</h4>
                        <span class="badge badge-warning">Viewer</span>
                    </div>
                    <p class="text-sm text-muted">
                        Observes live auction rounds, checks player profiles, and views final team compositions and pricing records.
                    </p>
                    <div class="role-badge-list">
                        <span class="badge badge-dark">Live View</span>
                        <span class="badge badge-dark">Player List</span>
                        <span class="badge badge-dark">Results Table</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
