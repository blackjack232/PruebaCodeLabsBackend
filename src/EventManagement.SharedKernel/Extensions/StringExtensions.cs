namespace EventManagement.SharedKernel.Extensions;

public static class StringExtensions
{
    public static bool IsNullOrEmpty(this string? value) => string.IsNullOrEmpty(value);

    public static bool IsNullOrWhiteSpace(this string? value) => string.IsNullOrWhiteSpace(value);

    public static string Truncate(this string value, int maxLength)
    {
        if (value?.Length > maxLength)
            return value[..maxLength];

        return value ?? string.Empty;
    }
}
