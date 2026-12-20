using System;
using Unity;
using System.Web;
using System.Web.UI.WebControls;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.DTOs;
using UserManagement.Application.Extensions;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class Logs : BasePage
    {
        private const int PageSize = 10;

        [Dependency]
        public IGetAllLogs GetAllLogsService { get; set; }

        private string CurrentUserName =>
            Session["UserName"] as string;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (string.IsNullOrWhiteSpace(CurrentUserName) ||
                !GetAllLogsService.CanView(CurrentUserName))
            {
                throw new HttpException(403, "Access denied.");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lnkBackToUsers.NavigateUrl = PageInfo.Users.Url;

            if (!IsPostBack)
                LoadLogs();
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

            int count = GetAllLogsService.GetCount(
                CurrentUserName, request);

            int totalPages = (int)Math.Ceiling(
                (double)count / PageSize);

            if (totalPages == 0)
                gvLogs.PageIndex = 0;
            else if (gvLogs.PageIndex >= totalPages)
                gvLogs.PageIndex = totalPages - 1;

            request.PageNumber = gvLogs.PageIndex + 1;

            gvLogs.VirtualItemCount = count;

            gvLogs.DataSource = GetAllLogsService.GetAll(
                CurrentUserName, request);

            gvLogs.DataBind();
        }

        protected void btnSearch_Click(
            object sender,
            EventArgs e)
        {
            gvLogs.PageIndex = 0;
            LoadLogs();
        }

        protected void btnShowAll_Click(
            object sender,
            EventArgs e)
        {
            txtSearch.SetValue(string.Empty);
            ddlLevel.SelectedIndex = 0;
            gvLogs.PageIndex = 0;

            LoadLogs();
        }

        protected void gvLogs_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvLogs.PageIndex = e.NewPageIndex;
            LoadLogs();
        }

        protected string GetPersianDate(object value)
        {
            return Convert.ToDateTime(value)
                .ToPersianDate();
        }
    }
}