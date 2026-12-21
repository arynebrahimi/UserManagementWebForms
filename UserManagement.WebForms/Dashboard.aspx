<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="UserManagement.WebForms.Dashboard" %>

<%@ Import Namespace="UserManagement.WebForms.Navigation" %>

<%@ Register Src="~/Controls/ToastControl.ascx"
    TagPrefix="uc"
    TagName="ToastControl" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Dashboard | User Management</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="dashboard-page">

    <form id="form1" runat="server">

        <uc:ToastControl
            ID="toastControl"
            runat="server" />

        <div class="dashboard-layout">

            <!-- Sidebar -->
            <aside class="dashboard-sidebar">

                <div class="dashboard-brand">
                    <span class="dashboard-logo">UM</span>
                    <span>User Management</span>
                </div>

                <div class="sidebar-section-title">
                    MAIN MENU
           
               
                </div>

                <nav class="dashboard-nav">

                    <a href="<%= ResolveUrl(PageInfo.Dashboard.Url) %>" class="nav-item active">
                        <span>▦</span>
                        Dashboard
                </a>

                    <a href="<%= ResolveUrl(PageInfo.Users.Url) %>" class="nav-item">
                        <span>♙</span>
                        Manage Users
                </a>
                    <a href="<%= ResolveUrl(PageInfo.Profile.Url) %>" class="nav-item">
                        <span>♙</span>
                        My Profile
</a>

                    <asp:HyperLink
                        ID="lnkLogs"
                        runat="server"
                        CssClass="nav-item"
                        Visible="false">
                    <span>▤</span>
                    System Logs
                </asp:HyperLink>

                </nav>

                <div class="sidebar-bottom">
                    <div class="sidebar-divider"></div>

                    <asp:Button
                        ID="btnLogout"
                        runat="server"
                        Text="Logout"
                        CssClass="dashboard-logout"
                        OnClick="btnLogout_Click" />
                </div>

            </aside>

            <!-- Main Content -->
            <main class="dashboard-main">

                <!-- Topbar -->
                <header class="dashboard-topbar">

                    <div>
                        <span class="topbar-label">OVERVIEW</span>
                        <h2>Dashboard</h2>
                    </div>

                    <div class="dashboard-profile">

                        <div class="profile-avatar">
                            <asp:Literal
                                ID="litAvatar"
                                runat="server"
                                Text="U" />
                        </div>

                        <div class="profile-info">
                            <asp:Label
                                ID="lblWelcome"
                                runat="server"
                                CssClass="profile-name" />

                            <asp:Label
                                ID="lblRole"
                                runat="server"
                                CssClass="profile-role" />
                        </div>

                    </div>

                </header>

                <!-- Welcome Section -->
                <section class="dashboard-welcome">

                    <div>
                        <span class="welcome-tag">USER MANAGEMENT SYSTEM
                    </span>

                        <h1>Welcome back, <%= Server.HtmlEncode(
                            (Session["FullName"] as string ?? "").Split(' ')[0]) %>!</h1>

                        <p>
                            Here's what's happening with your system today.
                   
                       
                        </p>
                    </div>

                    <div class="welcome-decoration">
                        <span>UM</span>
                    </div>

                </section>

                <!-- Statistics -->
                <section class="dashboard-section">

                    <div class="section-heading">
                        <div>
                            <h2>System Overview</h2>
                            <p>Summary of registered accounts</p>
                        </div>
                    </div>

                    <div class="statistics-grid">

                        <div class="stat-card total-card">

                            <div class="stat-icon">♙</div>

                            <span class="stat-label">Total Users
                        </span>

                            <asp:Label
                                ID="lblTotalUsers"
                                runat="server"
                                CssClass="stat-number"
                                Text="0" />

                            <span class="stat-description">Registered accounts
                        </span>

                        </div>

                        <div class="stat-card admin-card">

                            <div class="stat-icon">♛</div>

                            <span class="stat-label">Administrators
                        </span>

                            <asp:Label
                                ID="lblAdmins"
                                runat="server"
                                CssClass="stat-number"
                                Text="0" />

                            <span class="stat-description">Admin accounts
                        </span>

                        </div>

                        <div class="stat-card regular-card">

                            <div class="stat-icon">♧</div>

                            <span class="stat-label">Regular Users
                        </span>

                            <asp:Label
                                ID="lblRegularUsers"
                                runat="server"
                                CssClass="stat-number"
                                Text="0" />

                            <span class="stat-description">Standard accounts
                        </span>

                        </div>

                    </div>

                </section>

                <!-- Quick Actions -->
                <section class="dashboard-section">

                    <div class="section-heading">
                        <div>
                            <h2>Quick Actions</h2>
                            <p>Access your main features</p>
                        </div>
                    </div>

                    <div class="quick-actions-grid">

                        <a href="<%= ResolveUrl(PageInfo.Users.Url) %>" class="quick-action-card">

                            <div class="quick-action-icon">
                                ♙
                       
                           
                            </div>

                            <div>
                                <h3>Manage Users</h3>
                                <p>View, search and manage user accounts.</p>
                            </div>

                            <span class="quick-arrow">↗</span>

                        </a>

                        <asp:HyperLink
                            ID="lnkManageLogs"
                            runat="server"
                            CssClass="quick-action-card"
                            Visible="false">

                        <div class="quick-action-icon">
                            ▤
                        </div>

                        <div>
                            <h3>System Logs</h3>
                            <p>Review application errors and logs.</p>
                        </div>

                        <span class="quick-arrow">↗</span>

                    </asp:HyperLink>

                        <a href="<%= ResolveUrl(PageInfo.Register.Url) %>" class="quick-action-card">

                            <div class="quick-action-icon">
                                +
                       
                           
                            </div>

                            <div>
                                <h3>Create Account</h3>
                                <p>Register a new user account.</p>
                            </div>

                            <span class="quick-arrow">↗</span>

                        </a>

                    </div>

                </section>

                <asp:Label
                    ID="lblMessage"
                    runat="server"
                    CssClass="dashboard-message" />

                <footer class="dashboard-footer">
                    USER MANAGEMENT SYSTEM
               
                   

                    <span>Simple · Organized · Efficient</span>
                </footer>

            </main>

        </div>

    </form>

</body>
</html>
