using System;
using System.Web.UI;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Domain.Entities;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Register : Page
    {
        private readonly IAddUser _addUser;

        public Register(IAddUser addUser)
        {
            _addUser = addUser;
        }


        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            ErrorHandler.Execute(() =>
            {
                var request = new RegisterUserDto
                {
                    UserName = txtUsername.GetValue(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.GetValue(),
                    Email = txtEmail.GetValue()
                };

                _addUser.Add(request, out User user);

                Session["UserName"] = user.UserName;

                Response.Redirect("Users.aspx", false);
                Context.ApplicationInstance.CompleteRequest();

            },
            message => lblMessage.Text = message);
        }

    }
}