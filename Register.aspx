<%@ Page Title="Register - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="EliteAuctions.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .auth-container {
            min-height: calc(85vh - 72px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: var(--space-10) var(--space-4);
        }
        .auth-card {
            width: 100%;
            max-width: 500px;
            padding: var(--space-8);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-container">
        <div class="card auth-card">
            <div class="text-center" style="margin-bottom: var(--space-6);">
                <div class="brand-icon" style="margin: 0 auto var(--space-3) auto;">⚡</div>
                <h2>Create Your Account</h2>
                <p class="text-sm text-muted">Join tournament organizers and franchise owners</p>
            </div>

            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger">
                <asp:Literal ID="litAlertMsg" runat="server"></asp:Literal>
            </asp:Panel>

            <div class="form-group">
                <label class="form-label" for="<%= txtFullName.ClientID %>">Full Name</label>
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="e.g. Marcus Sterling"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtFullName"
                    ErrorMessage="Full Name is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="RegGroup" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtEmail.ClientID %>">Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="e.g. owner@apex.com"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="Email is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="RegGroup" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="Valid email required" Display="Dynamic" CssClass="validator-error" ValidationGroup="RegGroup" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= ddlRole.ClientID %>">Primary Role</label>
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control form-select">
                    <asp:ListItem Value="TeamOwner" Text="Franchise Owner / Team Manager" Selected="True"></asp:ListItem>
                    <asp:ListItem Value="Organizer" Text="Tournament Organizer"></asp:ListItem>
                    <asp:ListItem Value="Player" Text="Player / Spectator"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Minimum 6 characters"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="Password is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="RegGroup" />
            </div>

            <div class="form-group">
                <label class="form-label" for="<%= txtConfirmPassword.ClientID %>">Confirm Password</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Re-type password"></asp:TextBox>
                <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword"
                    ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" Display="Dynamic" CssClass="validator-error" ValidationGroup="RegGroup" />
            </div>

            <div class="form-group" style="margin-top: var(--space-4);">
                <asp:Button ID="btnRegister" runat="server" Text="Create Account" CssClass="btn btn-primary btn-block btn-lg" 
                    ValidationGroup="RegGroup" OnClick="btnRegister_Click" />
            </div>

            <div class="text-center" style="margin-top: var(--space-6); padding-top: var(--space-4); border-top: 1px solid var(--color-border);">
                <p class="text-sm text-muted" style="margin-bottom: 0;">
                    Already have an account? <a href="Login.aspx" class="font-semibold text-primary">Log in here</a>
                </p>
            </div>
        </div>
    </div>
</asp:Content>
