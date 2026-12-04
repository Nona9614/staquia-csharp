#if NETSTANDARD2_0
namespace System.Diagnostics.CodeAnalysis;

// The nullable flow attributes that ship with .NET Core 3.0+, so the netstandard2.0 build gives callers the same
// warnings (for example, `TryGetValue` tells the compiler when its out value is set).

/// <summary>The parameter is not null when the method returns <paramref name="returnValue" />.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class NotNullWhenAttribute(bool returnValue) : Attribute
{
    /// <summary>The return value that guarantees a non-null parameter.</summary>
    public bool ReturnValue { get; } = returnValue;
}

/// <summary>The parameter may be null when the method returns <paramref name="returnValue" />.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class MaybeNullWhenAttribute(bool returnValue) : Attribute
{
    /// <summary>The return value that allows a null parameter.</summary>
    public bool ReturnValue { get; } = returnValue;
}

/// <summary>The method never returns: it always throws.</summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class DoesNotReturnAttribute : Attribute;
#endif
