<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="UserManagement.WebForms.Home" %>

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
                    Welcome to our User Management System. <br />
                   Create your account or sign in to access
    your personalized dashboard.
                </p>

                <div class="home-actions">

                    <a href="Login.aspx" class="home-card login-card">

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

                    <a href="Register.aspx" class="home-card register-card">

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
