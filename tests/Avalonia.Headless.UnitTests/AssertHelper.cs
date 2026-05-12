#nullable enable

namespace Avalonia.Headless.UnitTests;

internal static class AssertHelper
{
    public static void True(bool condition, string? message = null)
    {
#if NUNIT
        Assert.That(condition, Is.True, message);
#elif XUNIT
        Assert.True(condition, message);
#elif TUNIT
        if (!condition)
            throw new global::TUnit.Assertions.Exceptions.AssertionException(message ?? "Expected condition to be true.");
#endif
    }

    public static void False(bool condition, string? message = null)
    {
#if NUNIT
        Assert.That(condition, Is.False, message);
#elif XUNIT
        Assert.False(condition, message);
#elif TUNIT
        if (condition)
            throw new global::TUnit.Assertions.Exceptions.AssertionException(message ?? "Expected condition to be false.");
#endif
    }

    public static void NotNull(object? value)
    {
#if NUNIT
        Assert.That(value, Is.Not.Null);
#elif XUNIT
        Assert.NotNull(value);
#elif TUNIT
        if (value is null)
            throw new global::TUnit.Assertions.Exceptions.AssertionException("Expected value to be non-null.");
#endif
    }

    public static void Equal<T>(T expected, T actual)
    {
#if NUNIT
        Assert.That(expected, Is.EqualTo(actual));
#elif XUNIT
        Assert.Equal(expected, actual);
#elif TUNIT
        if (!System.Collections.Generic.EqualityComparer<T>.Default.Equals(expected, actual))
            throw new global::TUnit.Assertions.Exceptions.AssertionException($"Expected {expected} but got {actual}.");
#endif
    }

    public static void Same(object? expected, object? actual)
    {
#if NUNIT
        Assert.That(expected, Is.SameAs(actual));
#elif XUNIT
        Assert.Same(expected, actual);
#elif TUNIT
        if (!ReferenceEquals(expected, actual))
            throw new global::TUnit.Assertions.Exceptions.AssertionException("Expected references to be the same instance.");
#endif
    }

}
