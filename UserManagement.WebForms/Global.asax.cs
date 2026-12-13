using System;
using System.Diagnostics;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.Interfaces;
using UserManagement.Persistence.BaseInfos.Persons;
using UserManagement.Persistence.BaseInfos.Users;
using UserManagement.Persistence.Data;
using UserManagement.Persistence.Services;
using UserManagement.WebForms.Common;
using UserManagement.WebForms.DependencyInjection;

namespace UserManagement.WebForms
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            var container = new UnityContainer();

            container.RegisterType<IDb, AppDbContext>();

            container.RegisterType<ISearchUsers, SearchUsers>();
            container.RegisterType<ISearchPersons, SearchPersons>();
            container.RegisterType<IGetAllUsers, GetAllUsers>();
            container.RegisterType<IGetUserById, GetUserById>();
            container.RegisterType<IUsernameExists, UsernameExists>();
            container.RegisterType<IAddUser, AddUser>();
            container.RegisterType<IUpdateUser, UpdateUser>();
            container.RegisterType<IDeleteUser, DeleteUser>();
            container.RegisterType<IAuthenticateUser, AuthenticateUser>();
            container.RegisterType<ILogService, LogService>();
            container.RegisterType<IGetAllLogs, GetAllLogs>();
            container.RegisterType<ErrorHandler>();
            container.RegisterType<IGetMyProfile, GetMyProfile>();
            container.RegisterType<IChangePassword, ChangePassword>();
            HttpRuntime.WebObjectActivator =
                new UnityServiceProvider(container);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        void Application_Error(object sender, EventArgs e)
        {
            try
            {
                Exception exception = Server.GetLastError();

                var errorHandler =
                    HttpRuntime.WebObjectActivator.GetService(
                        typeof(ErrorHandler)) as ErrorHandler;

                errorHandler?.HandleGlobalException(exception);
            }
            catch (Exception loggingException)
            {
                Trace.TraceError(
                    "Global error handling failed: {0}",
                    loggingException);
            }
            finally
            {
                Server.ClearError();

                string currentPage =
                    Request.AppRelativeCurrentExecutionFilePath;

                if (!currentPage.EndsWith(
                    "ErrorPage.aspx",
                    StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/ErrorPage.aspx", false);

                    Context.ApplicationInstance.CompleteRequest();
                }
            }
        }

    }
}
