using System;
using System.IO;
using System.Text;
using System.Web;
using UserManagement.Domain.Entities;

namespace UserManagement.WebForms.Common
{
    public class FallbackLogWriter
    {
        public void Write(
            Log log,
            Exception originalException,
            Exception loggingException)
        {
            if (log == null)
                throw new ArgumentNullException(nameof(log));

            if (originalException == null)
                throw new ArgumentNullException(nameof(originalException));

            if (loggingException == null)
                throw new ArgumentNullException(nameof(loggingException));

            if (!log.FallbackId.HasValue)
                log.FallbackId = Guid.NewGuid();

            if (log.CreatedAt == DateTime.MinValue)
                log.CreatedAt = DateTime.UtcNow;
            log.LoggingExceptionType =
    loggingException.GetType().FullName;

            log.LoggingExceptionMessage =
                loggingException.Message;

            log.LoggingStackTrace =
                loggingException.StackTrace;

            var content = new StringBuilder();

            content.AppendLine("========== FALLBACK LOG ==========");
            content.AppendLine("Fallback ID: " + log.FallbackId);
            content.AppendLine("Time (UTC): " +
                log.CreatedAt.ToUniversalTime().ToString("O"));
            content.AppendLine("Level: " + log.Level);
            content.AppendLine("User: " + log.UserName);
            content.AppendLine("Source: " + log.Source);

            content.AppendLine();
            content.AppendLine("========== Original Exception ==========");
            content.AppendLine("Exception Type: " +
                originalException.GetType().FullName);
            content.AppendLine("Message: " +
                originalException.Message);
            content.AppendLine("StackTrace:");
            content.AppendLine(
                originalException.StackTrace ?? "Not available");

            content.AppendLine();
            content.AppendLine("Exception Type: " +
                log.LoggingExceptionType);

            content.AppendLine("Message: " +
                log.LoggingExceptionMessage);

            content.AppendLine("StackTrace:");

            content.AppendLine(
                log.LoggingStackTrace ?? "Not available");

            content.AppendLine();
            content.AppendLine("========== END LOG ==========");

            string directoryPath = GetDirectoryPath();

            Directory.CreateDirectory(directoryPath);

            string fileName = "Fallback-" +
                DateTime.UtcNow.ToString("yyyyMMdd") + ".txt";

            string filePath = Path.Combine(
                directoryPath,
                fileName);

            lock (FallbackLogFileLock.SyncRoot)
            {
                using (var writer = new StreamWriter(
                    filePath,
                    true,
                    new UTF8Encoding(false)))
                {
                    writer.WriteLine(content.ToString());
                    writer.Flush();
                }
            }
        }

        private string GetDirectoryPath()
        {
            var context = HttpContext.Current;

            if (context != null)
            {
                return context.Server.MapPath(
                    "~/App_Data/Logs");
            }

            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "App_Data",
                "Logs");
        }
    }
    internal static class FallbackLogFileLock
    {
        public static readonly object SyncRoot =
            new object();
    }
}
