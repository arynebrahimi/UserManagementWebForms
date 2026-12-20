<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Profile.aspx.cs"
    Inherits="UserManagement.WebForms.Profile" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Profile | User Management</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="dashboard-page">

    <form id="form1" runat="server">

        <uc:ToastControl
            ID="toastControl"
            runat="server" />

        <main class="profile-container">

            <header class="profile-header">
                <h1>My Profile</h1>
                <p>Manage your personal information and account security.</p>
            </header>

            <!-- Personal Information -->
            <section class="profile-card">

                <h2>Personal Information</h2>

                <div class="profile-avatar">
                    <asp:Literal
                        ID="litAvatar"
                        runat="server" />
                </div>

                <p>Username</p>
                <asp:Label
                    ID="lblUsername"
                    runat="server" />

                <p>Full Name</p>
                <asp:TextBox
                    ID="txtFullName"
                    runat="server" />

                <p>Email</p>
                <asp:TextBox
                    ID="txtEmail"
                    runat="server"
                    TextMode="Email" />

                <asp:Button
                    ID="btnUpdateProfile"
                    runat="server"
                    Text="Save Changes"
                    OnClick="btnUpdateProfile_Click" />

               

            </section>

            <!-- Account Information -->
            <section class="profile-card">

                <h2>Account Information</h2>

                <p>Role</p>
                <asp:Label
                    ID="lblRole"
                    runat="server" />

                <p>Registration Date</p>
                <asp:Label
                    ID="lblCreatedAt"
                    runat="server" />

            </section>

            <!-- Change Password -->
            <section class="profile-card">

                <h2>Change Password</h2>

                <p>Current Password</p>
                <asp:TextBox
                    ID="txtCurrentPassword"
                    runat="server"
                    TextMode="Password" />

                <p>New Password</p>
                <asp:TextBox
                    ID="txtNewPassword"
                    runat="server"
                    TextMode="Password" />

                <p>Confirm New Password</p>
                <asp:TextBox
                    ID="txtConfirmPassword"
                    runat="server"
                    TextMode="Password" />

                <asp:Button
                    ID="btnChangePassword"
                    runat="server"
                    Text="Change Password"
                    OnClick="btnChangePassword_Click" />

            </section>

            <asp:HyperLink
                ID="lnkBack"
                runat="server"
                Text="← Back to Dashboard" />

        </main>

    </form>

</body>
</html>
