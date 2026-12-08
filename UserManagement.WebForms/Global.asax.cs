using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.Interfaces;
using UserManagement.Persistence.BaseInfos.Persons;
using UserManagement.Persistence.BaseInfos.Users;
using UserManagement.Persistence.Data;
using UserManagement.WebForms.DependencyInjection;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Persistence.Services;
using UserManagement.WebForms.Common;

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

            ErrorHandler.Initialize(
                container.Resolve<ILogService>());

            HttpRuntime.WebObjectActivator =
                new UnityServiceProvider(container);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();

            ErrorHandler.HandleGlobalException(exception);

            Server.ClearError();

            Response.Redirect("~/ErrorPage.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
