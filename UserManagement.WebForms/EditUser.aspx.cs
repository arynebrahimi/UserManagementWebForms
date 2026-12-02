using System;
using System.Web.UI;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;

namespace UserManagement.WebForms
{
    public partial class EditUser : Page
    {
        private readonly IGetUserById _getUserById;
        private readonly IUpdateUser _updateUser;

        public EditUser(
            IGetUserById getUserById,
            IUpdateUser updateUser)
        {
            _getUserById = getUserById;
            _updateUser = updateUser;
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!int.TryParse(Request.QueryString["id"], out int id))
                {
                    Response.Redirect("Users.aspx");
                    return;
                }

                var user = _getUserById.GetById(id);

                if (user == null || user.Person == null)
                {
                    Response.Redirect("Users.aspx");
                    return;
                }

                hfId.Value = user.Id.ToString();
                txtUsername.Text = user.UserName;
                txtFullName.Text = user.Person.FullName;
                txtEmail.Text = user.Person.Email;
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var request = new UpdateUserDto
                {
                    Id = Convert.ToInt32(hfId.Value),
                    UserName = txtUsername.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                _updateUser.Update(request);

                Response.Redirect("Users.aspx");

            }
            catch (UserManagementException ex)
            {
                lblMessage.Text = ex.Message;
            }
            catch (Exception)
            {
                lblMessage.Text = "An Unexpected Error Occured";

            }
        }
    }
}
