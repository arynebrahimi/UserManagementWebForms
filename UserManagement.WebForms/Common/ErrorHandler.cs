using System;
using System.Diagnostics;
using System.IO;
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
                throw new ArgumentNullException(nameof(logService));
        }

        public static bool Execute(
            Action operation,
            Action<string> displayError)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            if (displayError == null)
                throw new ArgumentNullException(nameof(displayError));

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
                displayError("An Unexpected Error Occurred.");
                return false;
            }
        }

        public static void HandleGlobalException(Exception exception)
        {
            if (exception == null)
                return;

            WriteLog("Error", exception);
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
                WriteFallbackLog(exception, loggingException);
            }
        }

        private static void WriteFallbackLog(
            Exception originalException,
            Exception loggingException)
        {
            try
            {
                string directory;

                var context = HttpContext.Current;

                if (context != null)
                {
                    directory = context.Server.MapPath(
                        "~/App_Data/Logs");
                }
                else
                {
                    directory = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "App_Data",
                        "Logs");
                }

                Directory.CreateDirectory(directory);

                string fileName =
                    "Fallback-" +
                    DateTime.UtcNow.ToString("yyyyMMdd") +
                    ".txt";

                string filePath = Path.Combine(
                    directory, fileName);

                string content =
                    "========================================" +
                    Environment.NewLine +
                    "Time (UTC): " + DateTime.UtcNow +
                    Environment.NewLine +
                    "Original Exception:" +
                    Environment.NewLine +
                    originalException +
                    Environment.NewLine +
                    "Logging Exception:" +
                    Environment.NewLine +
                    loggingException +
                    Environment.NewLine;

                File.AppendAllText(
                    filePath,
                    content,
                    System.Text.Encoding.UTF8);
            }
            catch (Exception fallbackException)
            {
                Trace.TraceError(
                    "Fallback logging failed: {0}",
                    fallbackException);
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
