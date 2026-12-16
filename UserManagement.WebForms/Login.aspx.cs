using System;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Login : BasePage
    {
        private readonly IAuthenticateUser _authenticateUser;

        public Login(IAuthenticateUser authenticateUser)
        {
            _authenticateUser = authenticateUser;
        }

        protected void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowToast(
                    "Please check your input.",
                    "warning");

                return;
            }

            try
            {
                var request = new LoginDto
                {
                    UserName = txtUsername.GetValue(),
                    Password = txtPassword.Text
                };

                _authenticateUser.Authenticate(
                    request,
                    out string authUsername);

                Session["UserName"] = authUsername;

                RedirectWithSuccess(
                    "Dashboard.aspx",
                    "Welcome back! You have logged in successfully.");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }
    }
}