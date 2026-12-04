namespace Nona9614.Staquia;

/// <summary>
/// Any error of the library, returned inside a <see cref="Result{T, TError}" /> (never thrown): match the records that
/// derive from it to know which one it is. Every error keeps the data that explains it as properties.
/// </summary>
/// <remarks>The errors are records: they compare by value, deconstruct, and work in <c>switch</c> patterns such as
/// <c>case ThresholdReachedError { Position: var position }</c>.</remarks>
public abstract record StaquiaError
{
    /// <summary>What failed and how to fix it.</summary>
    public abstract string Message { get; }

    /// <summary>The <see cref="Message" />.</summary>
    public sealed override string ToString() => Message;
}
