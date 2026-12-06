using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.DTOs;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;

namespace UserManagement.WebForms
{
    public partial class Logs : Page
    {
        private const int PageSize = 10;

        private readonly IGetAllLogs _getAllLogs;

        public Logs(IGetAllLogs getAllLogs)
        {
            _getAllLogs = getAllLogs;
        }

        private string CurrentUserName =>
            Session["UserName"] as string;

        protected override void OnInit(EventArgs e)
        {
            if (!_getAllLogs.CanView(CurrentUserName))
                throw new HttpException(403, "Access denied.");

            base.OnInit(e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                ExecuteLoadLogs();
        }

        private void ExecuteLoadLogs()
        {
            lblMessage.Text = string.Empty;

            ErrorHandler.Execute(
                LoadLogs,
                message => lblMessage.Text =
                    Server.HtmlEncode(message));
        }

        private void LoadLogs()
        {
            var request = new LogSearchDto
            {
                Keyword = txtSearch.GetValue(),

                Level = ddlLevel.SelectedValue,

                PageNumber = gvLogs.PageIndex + 1,

                PageSize = PageSize
            };

            int count = _getAllLogs.GetCount(
                CurrentUserName, request);

            int totalPages = (int)Math.Ceiling(
                (double)count / PageSize);

            if (totalPages == 0)
                gvLogs.PageIndex = 0;
            else if (gvLogs.PageIndex >= totalPages)
                gvLogs.PageIndex = totalPages - 1;

            request.PageNumber = gvLogs.PageIndex + 1;

            gvLogs.VirtualItemCount = count;

            gvLogs.DataSource = _getAllLogs.GetAll(
                CurrentUserName, request);

            gvLogs.DataBind();
        }

        protected void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            gvLogs.PageIndex = 0;

            ExecuteLoadLogs();
        }

        protected void btnShowAll_Click(
            object sender,
            EventArgs e)
        {
            txtSearch.SetValue(string.Empty);

            ddlLevel.SelectedIndex = 0;

            gvLogs.PageIndex = 0;

            ExecuteLoadLogs();
        }

        protected void gvLogs_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvLogs.PageIndex = e.NewPageIndex;

            ExecuteLoadLogs();
        }

        protected string GetPersianDate(object value)
        {
            return Convert.ToDateTime(value)
                .ToPersianDate();
        }
    }
}