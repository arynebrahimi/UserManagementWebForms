using System;
using System.Globalization;
using System.IO;
using System.Web;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Entities;

namespace UserManagement.WebForms.Common
{
    public class FallbackLogProcessor
    {
        private readonly ILogService _logService;

        private const string StartMarker =
            "========== FALLBACK LOG ==========";

        private const string OriginalMarker =
            "========== Original Exception ==========";

        private const string LoggingMarker =
            "========== Logging Exception ==========";

        private const string EndMarker =
            "========== END LOG ==========";

        public FallbackLogProcessor(ILogService logService)
        {
            _logService = logService ??
                throw new ArgumentNullException(nameof(logService));
        }

        public void ProcessPendingFiles()
        {
            string directoryPath = GetDirectoryPath();

            if (!Directory.Exists(directoryPath))
                return;

            string[] files = Directory.GetFiles(
                directoryPath,
                "Fallback-*.txt");

            foreach (string filePath in files)
            {
                try
                {
                    ProcessFile(filePath);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Fallback processing failed:");

                    System.Diagnostics.Debug.WriteLine(
                        "File: " + filePath);

                    System.Diagnostics.Debug.WriteLine(
                        ex.ToString());

                    System.Diagnostics.Trace.TraceError(
                        "Fallback processing failed. File: {0}, Error: {1}",
                        filePath,
                        ex.ToString());
                }
            }
        }

        private void ProcessFile(string filePath)
        {
            lock (FallbackLogFileLock.SyncRoot)
            {
                if (!File.Exists(filePath))
                    return;

                string content = File.ReadAllText(filePath);

                string[] records = content.Split(
                    new[] { StartMarker },
                    StringSplitOptions.RemoveEmptyEntries);

                foreach (string record in records)
                {
                    if (string.IsNullOrWhiteSpace(record))
                        continue;

                    Log log = ParseRecord(record);

                    _logService.Write(log);
                }

                File.Delete(filePath);
            }
        }


        private Log ParseRecord(string record)
        {
            int originalIndex = record.IndexOf(
                OriginalMarker,
                StringComparison.Ordinal);

            int loggingIndex = record.IndexOf(
                LoggingMarker,
                StringComparison.Ordinal);

            int endIndex = record.IndexOf(
                EndMarker,
                StringComparison.Ordinal);

            if (originalIndex < 0 ||
                endIndex < 0 ||
                originalIndex >= endIndex)
            {
                throw new FormatException(
                    "Invalid fallback log structure.");
            }

            string header = record.Substring(
                0,
                originalIndex);

            int originalContentStart =
                originalIndex + OriginalMarker.Length;

            string originalSection;
            string loggingSection;

            if (loggingIndex >= 0)
            {
                if (loggingIndex <= originalIndex ||
                    loggingIndex >= endIndex)
                {
                    throw new FormatException(
                        "Invalid Logging Exception position.");
                }

                originalSection = record.Substring(
                    originalContentStart,
                    loggingIndex - originalContentStart);

                loggingSection = record.Substring(
                    loggingIndex + LoggingMarker.Length,
                    endIndex - loggingIndex - LoggingMarker.Length);
            }
            else
            {

                const string exceptionTypeMarker =
                    "Exception Type:";

                int firstException = record.IndexOf(
                    exceptionTypeMarker,
                    originalContentStart,
                    StringComparison.Ordinal);

                int secondException = firstException < 0
                    ? -1
                    : record.IndexOf(
                        exceptionTypeMarker,
                        firstException + exceptionTypeMarker.Length,
                        StringComparison.Ordinal);

                if (firstException < 0 ||
                    secondException < 0 ||
                    secondException >= endIndex)
                {
                    throw new FormatException(
                        "Logging Exception section could not be found.");
                }

                originalSection = record.Substring(
                    originalContentStart,
                    secondException - originalContentStart);

                loggingSection = record.Substring(
                    secondException,
                    endIndex - secondException);
            }

            string fallbackIdText =
                GetLineValue(header, "Fallback ID:");

            string createdAtText =
                GetLineValue(header, "Time (UTC):");

            if (!Guid.TryParse(
                fallbackIdText,
                out Guid fallbackId))
            {
                throw new FormatException(
                    "Invalid FallbackId.");
            }

            if (!DateTime.TryParse(
                createdAtText,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTime createdAt))
            {
                throw new FormatException(
                    "Invalid log date.");
            }

            return new Log
            {
                FallbackId = fallbackId,

                CreatedAt = createdAt.ToUniversalTime(),

                Level = GetLineValue(header, "Level:"),

                UserName = GetLineValue(header, "User:"),

                Source = GetLineValue(header, "Source:"),


                ExceptionType = GetValueBetween(
                    originalSection,
                    "Exception Type:",
                    "Message:"),

                Message = GetValueBetween(
                    originalSection,
                    "Message:",
                    "StackTrace:"),

                StackTrace = GetStackTrace(
                    originalSection),


                LoggingExceptionType = GetValueBetween(
                    loggingSection,
                    "Exception Type:",
                    "Message:"),

                LoggingExceptionMessage = GetValueBetween(
                    loggingSection,
                    "Message:",
                    "StackTrace:"),

                LoggingStackTrace = GetStackTrace(
                    loggingSection)
            };
        }

        private string GetLineValue(
            string section,
            string key)
        {
            string[] lines = section.Split(
                new[] { "\r\n", "\n" },
                StringSplitOptions.None);

            foreach (string line in lines)
            {
                if (line.StartsWith(
                    key,
                    StringComparison.Ordinal))
                {
                    return line.Substring(
                        key.Length).Trim();
                }
            }

            throw new FormatException(
                "Missing field: " + key);
        }

        private string GetValueBetween(
            string section,
            string startMarker,
            string endMarker)
        {
            int start = section.IndexOf(
                startMarker,
                StringComparison.Ordinal);

            if (start < 0)
            {
                throw new FormatException(
                    "Missing field: " + startMarker);
            }

            start += startMarker.Length;

            int end = section.IndexOf(
                endMarker,
                start,
                StringComparison.Ordinal);

            if (end < 0)
            {
                throw new FormatException(
                    "Missing field: " + endMarker);
            }

            return section.Substring(
                start,
                end - start).Trim();
        }

        private string GetStackTrace(string section)
        {
            const string marker = "StackTrace:";

            int start = section.IndexOf(
                marker,
                StringComparison.Ordinal);

            if (start < 0)
            {
                throw new FormatException(
                    "StackTrace field not found.");
            }

            start += marker.Length;

            return section.Substring(start).Trim();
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
}