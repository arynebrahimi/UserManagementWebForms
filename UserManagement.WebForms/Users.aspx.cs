using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;

namespace UserManagement.WebForms
{
    public partial class Users : Page
    {
        public IGetAllUsers GetAllUsers { get; set; }

        public IDeleteUser DeleteUser { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            GetAllUsers = (IGetAllUsers)
                HttpRuntime.WebObjectActivator.GetService(
                    typeof(IGetAllUsers));

            DeleteUser = (IDeleteUser)
                HttpRuntime.WebObjectActivator.GetService(
                    typeof(IDeleteUser));

            if (!IsPostBack)
                LoadUsers();
        }

        private void LoadUsers()
        {
            var request = new UserSearchDto
            {
                Keyword = txtSearch.Text.Trim()
            };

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
            if (e.CommandName == "DeleteUser")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);

                    DeleteUser.Delete(id);

                    LoadUsers();
                }
                catch (UserManagementException ex)
                {
                   
                }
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
