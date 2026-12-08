<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ErrorPage.aspx.cs"
    Inherits="UserManagement.WebForms.ErrorPage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>System Error</title>
    <link href="Content/Site.css" rel="stylesheet" />
</head>
<body class="auth-page">

    <form id="form1" runat="server">

        <h2>Oops! Something went wrong.</h2>

        <p>
            An unexpected error occurred.
            Please try again later.
        </p>

        <asp:HyperLink
            ID="lnkHome"
            runat="server"
            NavigateUrl="~/Home.aspx"
            Text="Back to Home" />

    </form>

</body>
</html>