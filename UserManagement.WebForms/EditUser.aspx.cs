using System;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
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
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                Execute(LoadUser);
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowWarning("Please check your input.");
                return;
            }

            Execute(() =>
            {
                var request = new UpdateUserDto
                {
                    Id = Convert.ToInt32(hfId.Value),
                    UserName = txtUsername.GetValue(),
                    FullName = txtFullName.GetValue(),
                    Email = txtEmail.GetValue()
                };

                _updateUser.Update(request);

                RedirectToUsers();
            });
        }

        private void RedirectToUsers()
        {
            RedirectWithSuccess(
                  "Users.aspx",
                  "User updated successfully.");
        }
    }
}
