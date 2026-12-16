using System;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Exceptions;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class EditUser : BasePage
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
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadUser();
        }

        private void LoadUser()
        {
            if (!int.TryParse(
                Request.QueryString["id"],
                out int id))
            {
                RedirectToUsers();
                return;
            }

            var user = _getUserById.GetById(id);

            if (user == null || user.Person == null)
            {
                RedirectToUsers();
                return;
            }

            hfId.Value = user.Id.ToString();

            txtUsername.SetValue(user.UserName);
            txtFullName.SetValue(user.Person.FullName);
            txtEmail.SetValue(user.Person.Email);
        }

        protected void btnUpdate_Click(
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

            if (!int.TryParse(hfId.Value, out int userId))
            {
                ShowToast(
                    "Invalid user information.",
                    "error");

                return;
            }

            try
            {
                var request = new UpdateUserDto
                {
                    Id = userId,
                    UserName = txtUsername.GetValue(),
                    FullName = txtFullName.GetValue(),
                    Email = txtEmail.GetValue()
                };

                _updateUser.Update(request);

                RedirectWithSuccess(
                    "Users.aspx",
                    "User updated successfully.");
            }
            catch (UserManagementException ex)
            {
                ShowToast(ex.Message, "error");
            }
        }

        private void RedirectToUsers()
        {
            Response.Redirect("Users.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}