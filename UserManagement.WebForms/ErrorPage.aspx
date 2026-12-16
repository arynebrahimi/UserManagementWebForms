<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ErrorPage.aspx.cs"
    Inherits="UserManagement.WebForms.ErrorPage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport"
          content="width=device-width, initial-scale=1" />

    <title>System Error</title>

    <link href="Content/Site.css" rel="stylesheet" />

    <style>
        .error-container {
            max-width: 500px;
            margin: 100px auto;
            padding: 40px;
            text-align: center;
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 4px 20px rgba(0,0,0,0.08);
        }

        .error-icon {
            font-size: 55px;
            color: #dc3545;
            margin-bottom: 20px;
        }

        .error-container h2 {
            margin-bottom: 15px;
            color: #333333;
        }

        .error-container p {
            color: #777777;
            line-height: 1.8;
            margin-bottom: 25px;
        }

        .error-link {
            display: inline-block;
            padding: 11px 25px;
            background: #343a40;
            color: #ffffff;
            text-decoration: none;
            border-radius: 6px;
        }

        .error-link:hover {
            background: #23272b;
            color: #ffffff;
        }
    </style>
</head>

<body class="auth-page">

    <form id="form1" runat="server">

        <main class="error-container" role="alert">

            <div class="error-icon">
                &#9888;
            </div>

            <h2>Oops! Something went wrong.</h2>

            <p>
                An unexpected error occurred.
                Please try again later.
                If the problem persists, contact the administrator.
            </p>

            <asp:HyperLink
                ID="lnkHome"
                runat="server"
                NavigateUrl="~/Login.aspx"
                CssClass="error-link"
                Text="Back to Login" />

        </main>

    </form>

</body>
</html>