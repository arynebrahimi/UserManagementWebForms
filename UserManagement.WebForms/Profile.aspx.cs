using System;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Profile : BasePage
    {
        [Dependency]
        public IGetMyProfile GetMyProfileService { get; set; }

        [Dependency]
        public IUpdateMyProfile UpdateMyProfileService { get; set; }

        [Dependency]
        public IChangePassword ChangePasswordService { get; set; }

        private string CurrentUserName =>
            Session["UserName"] as string;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CurrentUserName))
            {
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
                Execute(LoadProfile);
        }

        private void LoadProfile()
        {
            var profile = GetMyProfileService.Get(CurrentUserName);

            if (profile == null)
                throw new UserManagementException("Profile not found.");

            lblUsername.Text =
                Server.HtmlEncode(profile.UserName);

            txtFullName.Text = profile.FullName;

            txtEmail.Text = profile.Email;

            lblRole.Text =
                Server.HtmlEncode(profile.Role);

            lblCreatedAt.Text =
                profile.CreatedAt.ToPersianDate();

            string avatarName =
                !string.IsNullOrWhiteSpace(profile.FullName)
                    ? profile.FullName
                    : profile.UserName;

            litAvatar.Text = Server.HtmlEncode(
                avatarName.Substring(0, 1).ToUpperInvariant());
        }

        protected void btnUpdateProfile_Click(
            object sender,
            EventArgs e)
        {
            Execute(() =>
            {
                var request = new UpdateMyProfileDto
                {
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text
                };

                UpdateMyProfileService.Update(
                    CurrentUserName,
                    request);

                LoadProfile();

            }, "Profile updated successfully.");
        }

        protected void btnChangePassword_Click(
            object sender,
            EventArgs e)
        {
            Execute(() =>
            {
                var request = new ChangePasswordDto
                {
                    CurrentPassword = txtCurrentPassword.Text,
                    NewPassword = txtNewPassword.Text,
                    ConfirmNewPassword = txtConfirmPassword.Text
                };

                ChangePasswordService.Change(
                    CurrentUserName,
                    request);

                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

            }, "Password changed successfully.");
        }
    }
}
