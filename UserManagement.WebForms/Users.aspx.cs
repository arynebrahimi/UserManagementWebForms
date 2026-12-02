using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Unity;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Extensions;

namespace UserManagement.WebForms
{
    public partial class Users : Page
    {
        private const int PageSize = 10;

        [Dependency]
        public IGetAllUsers GetAllUsers { get; set; }

        [Dependency]
        public IDeleteUser DeleteUser { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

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
                Keyword = txtSearch.Text.Trim(),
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
            LoadUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvUsers.PageIndex = 0;
            LoadUsers();
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            gvUsers.PageIndex = 0;
            LoadUsers();
        }

        protected void gvUsers_RowCommand(
        object sender,
        GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "DeleteUser")
                {
                    int id = Convert.ToInt32(e.CommandArgument);

                    DeleteUser.Delete(id);

                    LoadUsers();
                }
            }
            catch (UserManagementException ex)
            {
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.Text = "An unexpected error occurred.";
            }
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
