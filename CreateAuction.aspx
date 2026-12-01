<%@ Page Title="Create Tournament Auction - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="CreateAuction.aspx.cs" Inherits="EliteAuctions.CreateAuction" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .wizard-container {
            max-width: 800px;
            margin: var(--space-8) auto;
        }
        .step-indicator {
            display: flex;
            justify-content: space-between;
            margin-bottom: var(--space-8);
            position: relative;
        }
        .step-indicator::before {
            content: '';
            position: absolute;
            top: 20px;
            left: 20px;
            right: 20px;
            height: 2px;
            background-color: var(--color-border);
            z-index: 1;
        }
        .step-node {
            position: relative;
            z-index: 2;
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: var(--space-2);
        }
        .step-circle {
            width: 40px;
            height: 40px;
            border-radius: var(--radius-full);
            background-color: var(--color-white);
            border: 2px solid var(--color-border);
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: 700;
            color: var(--color-muted-text);
            transition: all var(--transition-fast);
        }
        .step-node.active .step-circle {
            border-color: var(--color-primary);
            background-color: var(--color-primary);
            color: var(--color-white);
            box-shadow: 0 0 0 4px var(--color-primary-tint);
        }
        .step-node.completed .step-circle {
            border-color: var(--color-success);
            background-color: var(--color-success);
            color: var(--color-white);
        }
        .step-title {
            font-size: var(--font-xs);
            font-weight: 600;
            color: var(--color-muted-text);
        }
        .step-node.active .step-title {
            color: var(--color-primary);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container wizard-container">
        <!-- Multi-step Indicator -->
        <div class="step-indicator">
            <div class="step-node <%= CurrentStep == 1 ? "active" : (CurrentStep > 1 ? "completed" : "") %>">
                <div class="step-circle">1</div>
                <span class="step-title">Tournament Info</span>
            </div>
            <div class="step-node <%= CurrentStep == 2 ? "active" : (CurrentStep > 2 ? "completed" : "") %>">
                <div class="step-circle">2</div>
                <span class="step-title">Sport & Rules</span>
            </div>
            <div class="step-node <%= CurrentStep == 3 ? "active" : (CurrentStep > 3 ? "completed" : "") %>">
                <div class="step-circle">3</div>
                <span class="step-title">Purse & Budgets</span>
            </div>
            <div class="step-node <%= CurrentStep == 4 ? "active" : (CurrentStep > 4 ? "completed" : "") %>">
                <div class="step-circle">4</div>
                <span class="step-title">Rosters & Slots</span>
            </div>
            <div class="step-node <%= CurrentStep == 5 ? "active" : "" %>">
                <div class="step-circle">5</div>
                <span class="step-title">Launch Summary</span>
            </div>
        </div>

        <div class="card">
            <asp:Panel ID="pnlCreateError" runat="server" Visible="false" CssClass="alert alert-danger">
                <asp:Literal ID="litCreateError" runat="server" />
            </asp:Panel>
            <!-- Step 1: Basic Info -->
            <asp:Panel ID="pnlStep1" runat="server">
                <h3 style="margin-bottom: var(--space-4);">Step 1: Tournament & Organization Details</h3>
                <div class="form-group">
                    <label class="form-label" for="<%= txtTitle.ClientID %>">Tournament / Auction Name</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="150" placeholder="Tournament or auction name"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle"
                        ErrorMessage="Tournament name is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="Step1" />
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= txtOrganizer.ClientID %>">Organizing Body / Association</label>
                    <asp:TextBox ID="txtOrganizer" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvOrganizer" runat="server" ControlToValidate="txtOrganizer"
                        ErrorMessage="Organizer is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="Step1" />
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= txtAuctionDate.ClientID %>">Auction Event Date</label>
                    <asp:TextBox ID="txtAuctionDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                </div>
            </asp:Panel>

            <!-- Step 2: Sport Category -->
            <asp:Panel ID="pnlStep2" runat="server" Visible="false">
                <h3 style="margin-bottom: var(--space-4);">Step 2: Sport Discipline & Bidding Constraints</h3>
                <div class="form-group">
                    <label class="form-label" for="<%= ddlSport.ClientID %>">Choose Sport Discipline</label>
                    <asp:DropDownList ID="ddlSport" runat="server" CssClass="form-control form-select" />
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= ddlTimerSeconds.ClientID %>">Bid Timer Duration Per Increment</label>
                    <asp:DropDownList ID="ddlTimerSeconds" runat="server" CssClass="form-control form-select">
                        <asp:ListItem Value="30" Text="30 Seconds" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="45" Text="45 Seconds"></asp:ListItem>
                        <asp:ListItem Value="60" Text="60 Seconds"></asp:ListItem>
                        <asp:ListItem Value="90" Text="90 Seconds"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </asp:Panel>

            <!-- Step 3: Purse & Budgets -->
            <asp:Panel ID="pnlStep3" runat="server" Visible="false">
                <h3 style="margin-bottom: var(--space-4);">Step 3: Team Salary Cap & Increments</h3>
                <div class="form-group">
                    <label class="form-label" for="<%= txtPurse.ClientID %>">Total Salary Cap / Team Purse (₹)</label>
                    <asp:TextBox ID="txtPurse" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= txtMinBidIncrement.ClientID %>">Minimum Bid Increment (₹)</label>
                    <asp:TextBox ID="txtMinBidIncrement" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
            </asp:Panel>

            <!-- Step 4: Rosters & Slots -->
            <asp:Panel ID="pnlStep4" runat="server" Visible="false">
                <h3 style="margin-bottom: var(--space-4);">Step 4: Squad Limits & Team Quotas</h3>
                <div class="form-group">
                    <label class="form-label" for="<%= txtTotalTeams.ClientID %>">Number of Participating Teams</label>
                    <asp:TextBox ID="txtTotalTeams" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= txtSquadSize.ClientID %>">Maximum Players Per Squad</label>
                    <asp:TextBox ID="txtSquadSize" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label" for="<%= txtMinPlayers.ClientID %>">Minimum Mandatory Players Per Squad</label>
                    <asp:TextBox ID="txtMinPlayers" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                </div>
            </asp:Panel>

            <!-- Step 5: Summary & Code Confirmation -->
            <asp:Panel ID="pnlStep5" runat="server" Visible="false">
                <div class="text-center">
                    <span class="badge badge-success" style="font-size: 0.9rem; margin-bottom: var(--space-2);">CONFIGURED</span>
                    <h3>Auction Setup Ready</h3>
                    <p class="text-muted">Review the parameters below before generating the secure lobby code.</p>
                </div>

                <div class="card card-wash" style="margin: var(--space-6) 0;">
                    <div class="flex justify-between" style="margin-bottom: 8px;">
                        <span class="text-muted">Tournament:</span>
                        <strong class="text-heading"><asp:Literal ID="litSummaryName" runat="server"></asp:Literal></strong>
                    </div>
                    <div class="flex justify-between" style="margin-bottom: 8px;">
                        <span class="text-muted">Sport:</span>
                        <strong class="text-heading"><asp:Literal ID="litSummarySport" runat="server"></asp:Literal></strong>
                    </div>
                    <div class="flex justify-between" style="margin-bottom: 8px;">
                        <span class="text-muted">Salary Cap:</span>
                        <strong class="text-primary"><asp:Literal ID="litSummaryPurse" runat="server"></asp:Literal></strong>
                    </div>
                    <div class="flex justify-between">
                        <span class="text-muted">Teams:</span>
                        <strong class="text-heading"><asp:Literal ID="litSummaryTeams" runat="server"></asp:Literal> Teams</strong>
                    </div>
                </div>

                <div class="alert alert-success">
                    <span>Generated Lobby Access Code: <strong><asp:Literal ID="litGeneratedCode" runat="server"></asp:Literal></strong></span>
                </div>
            </asp:Panel>

            <!-- Navigation Buttons -->
            <div class="flex justify-between" style="margin-top: var(--space-6); padding-top: var(--space-4); border-top: 1px solid var(--color-border);">
                <asp:Button ID="btnBack" runat="server" Text="Previous Step" CssClass="btn btn-outline" OnClick="btnBack_Click" CausesValidation="false" />
                <asp:Button ID="btnNext" runat="server" Text="Save & Proceed" CssClass="btn btn-primary" ValidationGroup="Step1" OnClick="btnNext_Click" />
            </div>
        </div>
    </div>
</asp:Content>
