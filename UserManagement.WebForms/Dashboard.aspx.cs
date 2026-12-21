using System;
using Unity;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class Dashboard : BasePage
    {
        [Dependency]
        public IGetMyProfile GetMyProfileService { get; set; }
        [Dependency]
        public IGetAllUsers GetAllUsers { get; set; }

        [Dependency]
        public IGetAllLogs GetAllLogs { get; set; }

        private string CurrentUserName =>
            Session["UserName"] as string;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(CurrentUserName))
            {
                Response.Redirect(ResolveUrl(PageInfo.Login.Url), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            lnkLogs.NavigateUrl = PageInfo.Logs.Url;
            lnkManageLogs.NavigateUrl = PageInfo.Logs.Url;

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            lblWelcome.Text = Server.HtmlEncode(CurrentUserName);
            {
                bool isAdmin =
                    GetAllLogs.CanView(CurrentUserName);

                lblRole.Text = isAdmin ? "Administrator" : "User";

                lnkLogs.Visible = isAdmin;
                lnkManageLogs.Visible = isAdmin;

                litAvatar.Text = Server.HtmlEncode(
                    CurrentUserName.Substring(0, 1)
                        .ToUpperInvariant());

                int totalUsers = GetAllUsers.GetCount();

                int adminCount = GetAllUsers.GetCount(
                    new UserSearchDto
                    {
                        Role = "Admin"
                    });

                int regularUsers = GetAllUsers.GetCount(
                    new UserSearchDto
                    {
                        Role = "User"
                    });

                lblTotalUsers.Text = totalUsers.ToString();
                lblAdmins.Text = adminCount.ToString();
                lblRegularUsers.Text = regularUsers.ToString();

            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();

            RedirectWithSuccess(
                PageInfo.Login.Url,
                "You have logged out successfully.");
        }
    }
}
