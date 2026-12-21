using FluentValidation;
using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;
using UserManagement.Application.BaseInfo.Logs;
using UserManagement.Application.BaseInfo.Persons.Interfaces;
using UserManagement.Application.BaseInfo.Users;
using UserManagement.Application.DTOs;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Validators;
using UserManagement.Application.Validators.Users;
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
        private static FallbackLogTimer _fallbackLogTimer;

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
            container.RegisterType<IValidator<RegisterUserDto>,RegisterUserValidator>();

            container.RegisterType<IValidator<LoginDto>,LoginUserValidator>();
            container.RegisterType<IValidator<RegisterUserDto>, RegisterUserValidator>();

            container.RegisterType<IUpdateUser, UpdateUser>();
            container.RegisterType<IDeleteUser, DeleteUser>();

            container.RegisterType<IAuthenticateUser, AuthenticateUser>();

            container.RegisterType<ILogService, LogService>();
            container.RegisterType<FallbackLogWriter>();
            container.RegisterType<FallbackLogProcessor>();
            container.RegisterType<FallbackLogTimer>();

            container.RegisterType<IGetAllLogs, GetAllLogs>();

            container.RegisterType<ErrorHandler>();

            container.RegisterType<IGetMyProfile, GetMyProfile>();
            container.RegisterType<IUpdateMyProfile, UpdateMyProfile>();
            container.RegisterType<IChangePassword, ChangePassword>();


            HttpRuntime.WebObjectActivator =
                new UnityServiceProvider(container);

            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            _fallbackLogTimer =
                container.Resolve<FallbackLogTimer>();

            _fallbackLogTimer.Start();
        }

        void Application_End(object sender, EventArgs e)
        {
            _fallbackLogTimer?.Stop();
        }
    }
}