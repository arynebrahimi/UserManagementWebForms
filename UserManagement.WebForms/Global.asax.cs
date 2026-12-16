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
        private static IUnityContainer _container;

        private static readonly object FallbackProcessingLock =
            new object();

        private static DateTime _lastFallbackProcessingUtc =
            DateTime.MinValue;

        private static bool _fallbackProcessingInProgress = false;

        private static readonly TimeSpan FallbackProcessingInterval =
            TimeSpan.FromMinutes(1);

        void Application_Start(object sender, EventArgs e)
        {
            var container = new UnityContainer();

            _container = container;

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
            container.RegisterType<FallbackLogWriter>();
            container.RegisterType<FallbackLogProcessor>();
            container.RegisterType<IGetAllLogs, GetAllLogs>();

            container.RegisterType<ErrorHandler>();

            container.RegisterType<IGetMyProfile, GetMyProfile>();
            container.RegisterType<IUpdateMyProfile, UpdateMyProfile>();
            container.RegisterType<IChangePassword, ChangePassword>();

            HttpRuntime.WebObjectActivator =
                new UnityServiceProvider(container);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        void Application_BeginRequest(object sender, EventArgs e)
        {
            lock (FallbackProcessingLock)
            {
                if (_container == null)
                    return;

                if (_fallbackProcessingInProgress)
                    return;

                if (DateTime.UtcNow - _lastFallbackProcessingUtc
                    < FallbackProcessingInterval)
                    return;

                _fallbackProcessingInProgress = true;

                _lastFallbackProcessingUtc = DateTime.UtcNow;
            }

            try
            {
                var processor =
                    _container.Resolve<FallbackLogProcessor>();

                processor.ProcessPendingFiles();
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Fallback processing error: {0}",
                    ex.ToString());
            }
            finally
            {
                lock (FallbackProcessingLock)
                {
                    _fallbackProcessingInProgress = false;
                }
            }
        }

        void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();

            string currentPage =
                Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;

            bool isErrorPage = currentPage.EndsWith(
                "ErrorPage.aspx",
                StringComparison.OrdinalIgnoreCase);

            try
            {
                if (exception != null)
                {
                    var errorHandler =
                        _container.Resolve<ErrorHandler>();

                    errorHandler.HandleGlobalException(exception);
                }
            }
            catch (Exception loggingException)
            {
                Trace.TraceError(
                    "Global error handling failed: {0}",
                    loggingException.ToString());
            }
            finally
            {
                Server.ClearError();

                if (!isErrorPage)
                {
                    try
                    {
                        Response.Clear();

                        Response.Redirect(
                            "~/ErrorPage.aspx",
                            false);

                        Context.ApplicationInstance.CompleteRequest();
                    }
                    catch (Exception redirectException)
                    {
                        Trace.TraceError(
                            "Error page redirection failed: {0}",
                            redirectException.ToString());
                    }
                }
                else
                {
                    Response.StatusCode = 500;
                    Response.TrySkipIisCustomErrors = true;
                }
            }
        }
    }
}