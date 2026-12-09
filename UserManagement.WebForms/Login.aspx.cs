using System;
using System.Web.UI;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.WebForms.Common;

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
            ErrorHandler.Execute(() =>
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

                Response.Redirect("Dashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();

            },
            message => lblMessage.Text = message);
        }
    }
}

