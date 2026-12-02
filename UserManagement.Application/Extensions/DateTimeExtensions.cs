using System;
using System.Globalization;

namespace UserManagement.Application.Extensions
{
    public static class DateTimeExtensions
    {
        public static string ToPersianDate(this DateTime date)
        {
            DateTime utcDate = DateTime.SpecifyKind(
                date, DateTimeKind.Utc);

            TimeZoneInfo iranTimeZone =
                TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");

            DateTime iranDate =
                TimeZoneInfo.ConvertTimeFromUtc(
                    utcDate, iranTimeZone);

            PersianCalendar calendar = new PersianCalendar();

            return string.Format(
                "{0:0000}/{1:00}/{2:00}",
                calendar.GetYear(iranDate),
                calendar.GetMonth(iranDate),
                calendar.GetDayOfMonth(iranDate));
        }
    }
}