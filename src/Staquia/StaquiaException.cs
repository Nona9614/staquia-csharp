namespace Nona9614.Staquia;

/// <summary>
/// Thrown only when you ask for it: by <see cref="Result{T, TError}.Expect" /> and
/// <see cref="Result{T, TError}.Unwrap" /> on a failed result. The library itself never throws for a failed operation.
/// </summary>
public sealed class StaquiaException : InvalidOperationException
{
    /// <summary>Creates the exception for a failed result.</summary>
    public StaquiaException(string message, object? error)
        : base(message) => Error = error;

    /// <summary>Creates the exception without an error.</summary>
    public StaquiaException()
    {
    }

    /// <summary>Creates the exception with a message.</summary>
    public StaquiaException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and its cause.</summary>
    public StaquiaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>The error of the result, usually a <see cref="StaquiaError" /> record to match.</summary>
    public object? Error { get; }
}
