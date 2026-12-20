using System;
using System.Web;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.Navigation;

namespace UserManagement.WebForms
{
    public partial class ErrorPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lnkHome.NavigateUrl = PageInfo.Login.Url;
            Exception exception = Server.GetLastError();

            if (exception == null)
                return;

            try
            {
                var errorHandler =
                    HttpRuntime.WebObjectActivator.GetService(
                        typeof(ErrorHandler)) as ErrorHandler;

                if (errorHandler != null)
                {
                    errorHandler.HandleGlobalException(exception);
                }
                else
                {
                    System.Diagnostics.Trace.TraceError(
                        "ErrorHandler could not be resolved.");
                }
            }
            catch (Exception loggingException)
            {
                System.Diagnostics.Trace.TraceError(
                    "Error page logging failed: {0}",
                    loggingException.ToString());
            }
            finally
            {
                Server.ClearError();

                Response.StatusCode = 500;
                Response.TrySkipIisCustomErrors = true;
            }
        }
    }
}