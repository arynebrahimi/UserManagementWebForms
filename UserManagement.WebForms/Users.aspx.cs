using System;
using System.Web.UI.WebControls;
using Unity;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class Users : BasePage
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
                Response.Redirect(ResolveUrl(PageInfo.Login.Url), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            lnkCreate.NavigateUrl = PageInfo.Register.Url;
            lnkLogs.NavigateUrl = PageInfo.Logs.Url;
            lnkLogs.Visible = GetAllLogs.CanView(username);

            if (!IsPostBack)
                LoadUsers();
        }

        protected string GetPersianDate(object value)
        {
            return Convert.ToDateTime(value).ToPersianDate();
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
            else if (totalPages == 0)
                gvUsers.PageIndex = 0;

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

            LoadUsers();
        }

        protected void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            gvUsers.PageIndex = 0;

            LoadUsers();
        }

        protected void btnShowAll_Click(
            object sender,
            EventArgs e)
        {
            txtSearch.SetValue(string.Empty);

            gvUsers.PageIndex = 0;

            LoadUsers();
        }

        protected void gvUsers_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteUser")
                return;

            int id = Convert.ToInt32(e.CommandArgument);

            try
            {
                DeleteUser.Delete(id);
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
                return;
            }

            LoadUsers();

            ShowToast(
                "User deleted successfully.",
                "success");
        }

        protected void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            RedirectWithSuccess(
                PageInfo.Login.Url,
                "You have logged out successfully.");
        }
    }
}