
using System;
using System.Web.UI;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;

namespace UserManagement.WebForms
{
    public partial class Login : Page
    {
        private readonly IAuthenticateUser _authenticateUser;

        public Login(IAuthenticateUser authenticateUser)
        {
            _authenticateUser = authenticateUser;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            var request = new LoginDto
            {
                UserName = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            try
            {
                _authenticateUser.Authenticate(request, out string authUsername);

                Session["UserName"] = authUsername;

                Response.Redirect("Users.aspx");
            }
            catch (UserManagementException ex)
            {
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.Text = "An Unexpected Error Occured";
            }
        }
    }
}

