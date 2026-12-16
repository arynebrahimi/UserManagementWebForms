using System;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Domain.Entities;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Register : BasePage
    {
        private readonly IAddUser _addUser;

        public Register(IAddUser addUser)
        {
            _addUser = addUser;
        }

        protected void btnRegister_Click(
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
                var request = new RegisterUserDto
                {
                    UserName = txtUsername.GetValue(),
                    Password = txtPassword.Text,
                    FullName = txtFullName.GetValue(),
                    Email = txtEmail.GetValue()
                };

                _addUser.Add(request, out User user);

                Session["UserName"] = user.UserName;

                RedirectWithSuccess(
                    "Users.aspx",
                    "Your account was created successfully.");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }
    }
}