namespace System;

#if !NET6_0_OR_GREATER
internal static class ArgumentNullExceptionCompat
{
    public static void ThrowIfNull(object? argument, string? paramName = null)
    {
        if (argument is null)
        {
            throw new ArgumentNullException(paramName);
        }
    }
}
#endif
