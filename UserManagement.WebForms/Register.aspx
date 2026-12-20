<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="UserManagement.WebForms.Register"%>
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
    <title>Register</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="auth-page">

    <form id="form1" runat="server">
         <uc:ToastControl
        ID="toastControl"
        runat="server" />

        <h2>Register</h2>
        <asp:HyperLink
            ID="lnkHome"
            runat="server"
            CssClass="home-button"
            Text="← Back to Home" />

        <p>Username</p>
        <uc:TextBoxControl
            ID="txtUsername"
            runat="server" />

        <p>Full Name</p>
        <uc:TextBoxControl
            ID="txtFullName"
            runat="server" />

        <p>Password</p>
        <asp:TextBox
            ID="txtPassword"
            runat="server"
            TextMode="Password" />

        <p>Email</p>
        <uc:TextBoxControl
            ID="txtEmail"
            runat="server"
            IsRequired="true"
            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
            RequiredErrorMessage="Email is required"
            InvalidErrorMessage="Invalid email address" />

        <br />
        <br />

        <asp:Button
            ID="btnRegister"
            runat="server"
            Text="Register"
            OnClick="btnRegister_Click" />

        <br />
        <br />

        <asp:Label
            ID="lblMessage"
            runat="server" />

        <p>
            Already have an Account?
           
            <a href="<%= ResolveUrl(PageInfo.Login.Url) %>">Login</a>
        </p>

    </form>

</body>
</html>
