using System;
using System.Web;
using System.Web.UI;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.DTOs;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Dashboard : Page
    {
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
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            lblWelcome.Text = Server.HtmlEncode(CurrentUserName);

            ErrorHandler.Execute(
                () =>
                {
                    bool isAdmin =
                        GetAllLogs.CanView(CurrentUserName);

                    lblRole.Text = isAdmin ? "Administrator" : "User";

                    lnkLogs.Visible = isAdmin;
                    litAvatar.Text = Server.HtmlEncode(
    CurrentUserName.Substring(0, 1).ToUpperInvariant());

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
                },
                message =>
                {
                    lblMessage.Text = Server.HtmlEncode(message);
                });
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
