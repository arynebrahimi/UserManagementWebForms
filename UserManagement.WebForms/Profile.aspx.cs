using System;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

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
            lnkBack.NavigateUrl = PageInfo.Dashboard.Url;

            if (string.IsNullOrWhiteSpace(CurrentUserName))
            {
                Response.Redirect(ResolveUrl(PageInfo.Login.Url), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
                LoadProfile();
        }

        private void LoadProfile()
        {
            var profile =
                GetMyProfileService.Get(CurrentUserName);

            if (profile == null)
                throw new InvalidOperationException(
                    "Profile not found.");

            lblUsername.Text =
                Server.HtmlEncode(profile.UserName);

            lblRole.Text =
                Server.HtmlEncode(profile.Role);

            txtFullName.Text = profile.FullName;

            txtEmail.Text = profile.Email;

            lblCreatedAt.Text =
                profile.CreatedAt.ToPersianDate();

            string avatarText =
                !string.IsNullOrWhiteSpace(profile.FullName)
                    ? profile.FullName.Substring(0, 1)
                    : profile.UserName.Substring(0, 1);

            litAvatar.Text =
                Server.HtmlEncode(
                    avatarText.ToUpperInvariant());
        }

        protected void btnUpdateProfile_Click(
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
                var request = new UpdateMyProfileDto
                {
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text
                };

                UpdateMyProfileService.Update(
                    CurrentUserName,
                    request);

                LoadProfile();

                ShowToast(
                    "Profile updated successfully.",
                    "success");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }

        protected void btnChangePassword_Click(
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

                ShowToast(
                    "Password changed successfully.",
                    "success");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }
    }
}