using System;
using System.Web.UI;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.WebForms.Common;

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
                Response.Redirect("Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ErrorHandler.Execute(
                    () => LoadUser(),
                    message => lblMessage.Text = message
                );
            }
        }

        private void LoadUser()
        {
            if (!int.TryParse(Request.QueryString["id"], out int id))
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
                return;

            ErrorHandler.Execute(() =>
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

            },
            message => lblMessage.Text = message);
        }

        private void RedirectToUsers()
        {
            Response.Redirect("Users.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
