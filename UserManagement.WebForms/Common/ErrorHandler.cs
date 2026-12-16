using System;
using System.Diagnostics;
using System.Web;
using UserManagement.Application.Exceptions;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.WebForms.Common
{
    public class ErrorHandler
    {
        private readonly ILogService _logService;
        private readonly FallbackLogWriter _fallbackLogWriter;

        public ErrorHandler(
            ILogService logService,
            FallbackLogWriter fallbackLogWriter)
        {
            _logService = logService ??
                throw new ArgumentNullException(nameof(logService));

            _fallbackLogWriter = fallbackLogWriter ??
                throw new ArgumentNullException(nameof(fallbackLogWriter));
        }
        public void HandleGlobalException(Exception exception)
        {
            if (exception == null)
                return;

            WriteLog("Error", exception);
        }

        private void WriteLog(
            string level,
            Exception exception)
        {
            Log log;

            try
            {
                var context = HttpContext.Current;

                log = new Log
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
            }
            catch (Exception loggingException)
            {
                Trace.TraceError(
                    "Failed to create log. Original: {0}, Logging: {1}",
                    exception.GetType().FullName,
                    loggingException.GetType().FullName);

                return;
            }

            try
            {
                _logService.Write(log);
            }
            catch (Exception databaseException)
            {
                try
                {
                    _fallbackLogWriter.Write(
                     log,
                     exception,
                     databaseException);

                    Trace.TraceWarning(
                        "Database logging failed. Log saved to fallback file. Error: {0}",
                        databaseException.GetType().FullName);
                }
                catch (Exception fallbackException)
                {
                    Trace.TraceError(
                        "Database and fallback logging failed. Database: {0}, Fallback: {1}",
                        databaseException.GetType().FullName,
                        fallbackException.GetType().FullName);
                }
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