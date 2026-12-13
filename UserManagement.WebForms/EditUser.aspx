<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="EditUser.aspx.cs"
    Inherits="UserManagement.WebForms.EditUser" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<%@ Register Src="~/Controls/TextBoxControl.ascx"
    TagPrefix="uc"
    TagName="TextBoxControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Edit User</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <uc:ToastControl
    ID="toastControl"
    runat="server" />

        <h2>Edit User</h2>

        <asp:HiddenField ID="hfId" runat="server" />

        <p>Username</p>
        <uc:TextBoxControl
            ID="txtUsername"
            runat="server" />

        <p>Full Name</p>
        <uc:TextBoxControl
            ID="txtFullName"
            runat="server" />

        <p>Email</p>
        <uc:TextBoxControl
            ID="txtEmail"
            runat="server"
            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
            InvalidErrorMessage="Invalid email address" />

        <br />
        <br />

        <asp:Button ID="btnUpdate" runat="server"
            Text="Update"
            OnClick="btnUpdate_Click" />

        <br />
        <br />

        <asp:Label ID="lblMessage" runat="server" />

    </form>
</body>
</html>
