<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Register.aspx.cs"
    Inherits="UserManagement.WebForms.Register" %>
<%@ Register Src="~/Controls/TextBoxControl.ascx"
    TagPrefix="uc"
    TagName="TextBoxControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Register</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <h2>Register</h2>

        <div>
            <uc:TextBoxControl
    ID="txtUsername"
    runat="server" />
        </div>

        <div>
            <label>Password</label>
            <asp:TextBox ID="txtPassword" runat="server"
                TextMode="Password" />
        </div>

        <div>
            <uc:TextBoxControl
    ID="txtFullName"
    runat="server" />
        </div>

        <div>
            
<div>
    <label>Email</label>

    <uc:TextBoxControl
        ID="txtEmail"
        runat="server"
        IsRequired="true"
        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
        RequiredErrorMessage="Email is required"
        InvalidErrorMessage="Invalid email address" />
</div>

        </div>

        <br />

        <asp:Button ID="btnRegister" runat="server"
            Text="Register"
            OnClick="btnRegister_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server" />

        <p>
            Already have an Account?
            <a href="Login.aspx">Login</a>
        </p>

    </form>
</body>
</html>