using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;
using UserManagement.Application.BaseInfo.Logs;

namespace UserManagement.WebForms
{
    public partial class Users : Page
    {
        private const int PageSize = 10;

        [Dependency]
        public IGetAllUsers GetAllUsers { get; set; }

        [Dependency]
        public IDeleteUser DeleteUser { get; set; }
        [Dependency]
        public IGetAllLogs GetAllLogs { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            string username = Session["UserName"] as string;

            if (string.IsNullOrWhiteSpace(username))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lnkLogs.Visible = false;

            ErrorHandler.Execute(
                () => lnkLogs.Visible = GetAllLogs.CanView(username),
                message => lblMessage.Text = message);

            if (!IsPostBack)
                ExecuteLoadUsers();
        }

        protected string GetPersianDate(object value)
        {
            return Convert.ToDateTime(value).ToPersianDate();
        }

        private void ExecuteLoadUsers()
        {
            ErrorHandler.Execute(
                () => LoadUsers(),
                message => lblMessage.Text = message
            );
        }

        private void LoadUsers()
        {
            var request = new UserSearchDto
            {
                Keyword = txtSearch.GetValue(),
                PageNumber = gvUsers.PageIndex + 1,
                PageSize = PageSize
            };

            int count = GetAllUsers.GetCount(request);

            int totalPages = (int)Math.Ceiling(
                (double)count / PageSize);

            if (totalPages > 0 && gvUsers.PageIndex >= totalPages)
                gvUsers.PageIndex = totalPages - 1;

            request.PageNumber = gvUsers.PageIndex + 1;

            gvUsers.VirtualItemCount = count;

            gvUsers.DataSource = GetAllUsers.GetAll(request);
            gvUsers.DataBind();
        }

        protected void gvUsers_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;

            ExecuteLoadUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvUsers.PageIndex = 0;

            ExecuteLoadUsers();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.SetValue("");
            gvUsers.PageIndex = 0;

            ExecuteLoadUsers();
        }

        protected void gvUsers_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteUser")
                return;

            ErrorHandler.Execute(() =>
            {
                int id = Convert.ToInt32(e.CommandArgument);

                DeleteUser.Delete(id);

                LoadUsers();

            },
            message => lblMessage.Text = message);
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
