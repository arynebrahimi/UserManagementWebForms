<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="UserManagement.WebForms.Home"%>
<%@ Import Namespace="UserManagement.WebForms.Navigation" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Welcome | User Management</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="Content/Site.css" rel="stylesheet" />
</head>

<body class="home-page">

    <form id="form1" runat="server">

        <main class="home-container">

            <header class="home-header">
                <div class="home-logo">
                    <span class="logo-icon">UM</span>
                    <span>User Management</span>
                </div>

                <span class="header-label">WELCOME</span>
            </header>

            <section class="home-content">

                <div class="home-badge">
                    <span class="status-dot"></span>
                    USER MANAGEMENT SYSTEM
           
                </div>

                <h1>Manage Your Users.
               
                    <span>Simply & Securely.</span>
                </h1>

                <p class="hero-description">
                    Welcome to our User Management System.
                    <br />
                    Create your account or sign in to access
    your personalized dashboard.
                </p>

                <div class="home-actions">

                    <a href="<%= ResolveUrl(PageInfo.Login.Url) %>" class="home-card login-card">

                        <div class="card-icon">
                            <span>→</span>
                        </div>

                        <div class="card-content">
                            <h2>Login</h2>
                            <p>
                                Already have an account?
                            Sign in to continue.
                       
                            </p>
                        </div>

                        <span class="card-arrow">↗</span>

                    </a>

                    <a href="<%= ResolveUrl(PageInfo.Register.Url) %>" class="home-card register-card">

                        <div class="card-icon">
                            <span>+</span>
                        </div>

                        <div class="card-content">
                            <h2>Create Account</h2>
                            <p>
                                New here? Create your account
                            and get started.
                       
                            </p>
                        </div>

                        <span class="card-arrow">↗</span>

                    </a>

                </div>

                <div class="home-features">

                    <div class="feature-item">
                        <div class="feature-icon">♧</div>
                        <div>
                            <h3>Secure Authentication</h3>
                            <p>Protected access to your account.</p>
                        </div>
                    </div>

                    <div class="feature-item">
                        <div class="feature-icon">◎</div>
                        <div>
                            <h3>User Management</h3>
                            <p>Manage users in one organized place.</p>
                        </div>
                    </div>

                    <div class="feature-item">
                        <div class="feature-icon">◇</div>
                        <div>
                            <h3>Role Based Access</h3>
                            <p>Different permissions for each role.</p>
                        </div>
                    </div>

                </div>


                <div class="home-footer">
                    <span>USER MANAGEMENT SYSTEM</span>
                    <span>Simple · Organized · Efficient</span>
                </div>

            </section>

            <div class="home-decoration decoration-one"></div>
            <div class="home-decoration decoration-two"></div>

        </main>

    </form>

</body>
</html>
