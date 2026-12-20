using System;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Domain.Entities;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class Register : BasePage
    {
        [Dependency]
        public IAddUser AddUserService { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            lnkHome.NavigateUrl = PageInfo.Home.Url;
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

                AddUserService.Add(request, out User user);

                Session["UserName"] = user.UserName;

                RedirectWithSuccess(
                    PageInfo.Users.Url,
                    "Your account was created successfully.");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }
    }
}