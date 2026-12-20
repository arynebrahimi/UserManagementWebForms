<%@ Page Language="C#" Async="true" AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="UserManagement.WebForms.Login"%>
<%@ Import Namespace="UserManagement.WebForms.Navigation" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<%@ Register Src="~/Controls/TextBoxControl.ascx"
    TagPrefix="uc"
    TagName="TextBoxControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body class="auth-page">
    <form id="form1" runat="server">
        <uc:ToastControl
        ID="toastControl"
        runat="server" />

        <h2>Login</h2>
        <asp:HyperLink
            ID="lnkHome"
            runat="server"
            CssClass="home-button"
            Text="← Back to Home" />

        <p>Username</p>
        <uc:TextBoxControl
            ID="txtUsername"
            runat="server" />
        <p>Password</p>
        <asp:TextBox ID="txtPassword" runat="server"
            TextMode="Password" />

        <br />
        <br />

        <asp:Button ID="btnLogin" runat="server"
            Text="Login"
            OnClick="btnLogin_Click" />

        <br />
        <br />

        <asp:Label ID="lblMessage" runat="server" />

        <p>
            Don't have an account?
        <a href="<%= ResolveUrl(PageInfo.Register.Url) %>"><%= PageInfo.Register.Title %></a>
        </p>

    </form>
</body>
</html>
