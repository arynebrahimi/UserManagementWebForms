using System;
using System.Diagnostics;
using System.Web;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.WebForms.Common
{
    public static class ErrorHandler
    {
        private static ILogService _logService;

        public static void Initialize(ILogService logService)
        {
            _logService = logService ??
                throw new ArgumentNullException(
                    nameof(logService));
        }

        public static bool Execute(
            Action operation,
            Action<string> displayError)
        {
            if (operation == null)
                throw new ArgumentNullException(
                    nameof(operation));

            if (displayError == null)
                throw new ArgumentNullException(
                    nameof(displayError));

            try
            {
                operation();

                return true;
            }
            catch (UserManagementException ex)
            {
                WriteLog("Warning", ex);

                displayError(ex.Message);

                return false;
            }
            catch (Exception ex)
            {
                WriteLog("Error", ex);

                displayError(
                    "An Unexpected Error Occurred.");

                return false;
            }
        }

        private static void WriteLog(
            string level,
            Exception exception)
        {
            try
            {
                var context = HttpContext.Current;

                var log = new Log
                {
                    Level = level,

                    Message = exception is UserManagementException
                     ? Limit(exception.Message, 2000)
                     : "Unexpected application error.",

                    ExceptionType = Limit(
                        exception.GetType().FullName, 300),

                    StackTrace = exception.StackTrace,

                    Source = Limit(
                        context?.Request?.AppRelativeCurrentExecutionFilePath,
                        300),

                    UserName = Limit(
                        context?.Session?["UserName"] as string,
                        256)
                };

                _logService.Write(log);
            }
            catch (Exception loggingException)
            {
                Trace.TraceError(
                    "Logging failed. Original: {0}, Logging: {1}",
                    exception.GetType().FullName,
                    loggingException.GetType().FullName);
            }
        }

        private static string Limit(
            string value,
            int maxLength)
        {
            if (value == null || value.Length <= maxLength)
                return value;

            return value.Substring(0, maxLength);
        }
    }
}