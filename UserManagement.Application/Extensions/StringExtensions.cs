namespace UserManagement.Application.Extensions
{
    public static class StringExtensions
    {
        public static string ToSafeTrim(this string value)
        {
            return value?.Trim() ?? string.Empty;
        }
    }
}