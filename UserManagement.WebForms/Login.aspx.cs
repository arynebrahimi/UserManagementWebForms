using System;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class Login : BasePage
    {
        [Dependency]
        public IGetMyProfile GetMyProfileService { get; set; }
        
        [Dependency]
        public IAuthenticateUser AuthenticateUser { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            lnkHome.NavigateUrl = PageInfo.Home.Url;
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

                AuthenticateUser.Authenticate(
                    request,
                    out string authUsername);

                Session["UserName"] = authUsername;
                var profile = GetMyProfileService.Get(authUsername);
                Session["FullName"] = profile.FullName;  

                RedirectWithSuccess(
                    PageInfo.Dashboard.Url,
                    "Welcome back! You have logged in successfully.");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }
    }
}