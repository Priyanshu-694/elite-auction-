<%@ Page Title="Sign In - Elite Auctions" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EliteAuctions.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .auth-container {
            min-height: calc(80vh - 72px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: var(--space-10) var(--space-4);
        }
        .auth-card {
            width: 100%;
            max-width: 440px;
            padding: var(--space-8);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="auth-container">
        <div class="card auth-card">
            <div class="text-center" style="margin-bottom: var(--space-6);">
                <div class="brand-icon" style="margin: 0 auto var(--space-3) auto;">⚡</div>
                <h2>Welcome Back</h2>
                <p class="text-sm text-muted">Sign in to your Elite Auctions account</p>
            </div>

            <asp:Panel ID="pnlAlert" runat="server" Visible="false" CssClass="alert alert-danger">
                <asp:Literal ID="litAlertMsg" runat="server"></asp:Literal>
            </asp:Panel>

            <div class="form-group">
                <label class="form-label" for="<%= txtEmail.ClientID %>">Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="e.g. captain@apexpredators.com"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="Email is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="LoginGroup" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="Enter a valid email address" Display="Dynamic" CssClass="validator-error" ValidationGroup="LoginGroup" />
            </div>

            <div class="form-group">
                <div class="flex justify-between items-center">
                    <label class="form-label" for="<%= txtPassword.ClientID %>">Password</label>
                    <a href="#" class="text-xs text-primary font-medium">Forgot password?</a>
                </div>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
                    ErrorMessage="Password is required" Display="Dynamic" CssClass="validator-error" ValidationGroup="LoginGroup" />
            </div>

            <div class="form-group" style="margin-top: var(--space-2);">
                <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn btn-primary btn-block btn-lg" 
                    ValidationGroup="LoginGroup" OnClick="btnLogin_Click" />
            </div>

            <div class="text-center" style="margin-top: var(--space-6); padding-top: var(--space-4); border-top: 1px solid var(--color-border);">
                <p class="text-sm text-muted" style="margin-bottom: 0;">
                    Don't have an account? <a href="Register.aspx" class="font-semibold text-primary">Create an account</a>
                </p>
            </div>
        </div>
    </div>
</asp:Content>
