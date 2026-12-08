using System.Diagnostics.CodeAnalysis;

namespace Nona.Staquia;

/// <summary>
/// The outcome of an operation that can fail: an Ok with a <see cref="Value" />, or an Err with an
/// <see cref="Error" />. The library returns its errors instead of throwing them, because some are warnings that still
/// carry a valid position (<see cref="ThresholdReachedError" />, <see cref="CollisionRiskError" />).
/// </summary>
/// <remarks>
/// <para>Check <see cref="IsOk" />, use <see cref="TryGetValue" />, or <see cref="Match{TResult}" /> both cases, and
/// handle the error: it tells what failed and how to fix it. <see cref="Expect" /> is the quick path for what can only
/// fail by a bug (a configuration written by hand). <see cref="Unwrap" /> throws the error without saying why it was
/// not expected: keep it as a last resort, for scripts and tests.</para>
/// <para>The helpers of Rust's <c>Result</c> work without checking first: <see cref="Map{TNew}" /> and
/// <see cref="MapErr{TNewError}" /> change the value or the error, <see cref="AndThen{TNew}" /> chains an operation that
/// can fail and <see cref="OrElse{TNewError}" /> recovers from an error, <see cref="UnwrapOr" /> and
/// <see cref="UnwrapOrElse" /> give a fallback instead of throwing, <see cref="IsOkAnd" /> and <see cref="IsErrAnd" />
/// test a condition, <see cref="Inspect" /> and <see cref="InspectErr" /> read the value or the error.</para>
/// <para>A <c>default</c> result was never set: it is not Ok, and reading its error throws.</para>
/// </remarks>
/// <typeparam name="T">The value of a success.</typeparam>
/// <typeparam name="TError">The error of a failure.</typeparam>
public readonly partial struct Result<T, TError> : IEquatable<Result<T, TError>>
{
    private const byte Unset = 0;
    private const byte Success = 1;
    private const byte Failure = 2;

    private readonly T? _value;
    private readonly TError? _error;
    private readonly byte _state;

    private Result(T? value, TError? error, byte state)
    {
        _value = value;
        _error = error;
        _state = state;
    }

    /// <summary>A success with its value.</summary>
#pragma warning disable CA1000 // The factories belong to the generic type, like Rust's Ok and Err
    public static Result<T, TError> Ok(T value) => new(value, default, Success);

    /// <summary>A failure with its error.</summary>
    public static Result<T, TError> Err(TError error) => new(default, error, Failure);
#pragma warning restore CA1000

    /// <summary>Whether the operation succeeded: <see cref="Value" /> can be read.</summary>
    public bool IsOk => _state == Success;

    /// <summary>Whether the operation failed: <see cref="Error" /> can be read (<see langword="false" /> for a
    /// <c>default</c> result).</summary>
    public bool IsErr => _state == Failure;

    /// <summary>The value of a success.</summary>
    /// <exception cref="InvalidOperationException">The result is not Ok.</exception>
    public T Value => _state == Success ? _value! : throw new InvalidOperationException(
        $"The result has no value, check IsOk first: {Describe()}");

    /// <summary>The error of a failure.</summary>
    /// <exception cref="InvalidOperationException">The result is not an Err.</exception>
    public TError Error => _state == Failure ? _error! : throw new InvalidOperationException(
        _state == Success ? "The result is Ok, it has no error." : "The result was never set (default), it has no error.");

    /// <summary>The value of a success, with the error of a failure, in one check.</summary>
    /// <example><code>
    /// if (system.Next(position).TryGetValue(out var next, out var error)) Save(next);
    /// else Log(error.Message);
    /// </code></example>
    public bool TryGetValue([MaybeNullWhen(false)] out T value, [MaybeNullWhen(true)] out TError error)
    {
        value = _value;
        error = _error;
        return _state == Success;
    }

    /// <summary>The value of whichever function matches the result.</summary>
    public TResult Match<TResult>(Func<T, TResult> ok, Func<TError, TResult> err)
    {
#if NETSTANDARD2_0
        if (ok is null || err is null)
        {
            throw new ArgumentNullException(ok is null ? nameof(ok) : nameof(err));
        }
#else
        ArgumentNullException.ThrowIfNull(ok);
        ArgumentNullException.ThrowIfNull(err);
#endif
        return _state == Success ? ok(_value!) : err(Error);
    }

    /// <summary>Returns the value, or throws a <see cref="StaquiaException" /> with <paramref name="message" />,
    /// followed by the message of the error, which is kept in <see cref="StaquiaException.Error" />. State why the
    /// operation can't fail here: the quick path for what is certain, like a configuration written by hand.</summary>
    public T Expect(string message) => _state == Success
        ? _value!
        : throw new StaquiaException($"{message}: {Describe()}", _error);

    /// <summary>Returns the value, or throws a <see cref="StaquiaException" /> with the error, without saying why it
    /// was not expected. A last resort for scripts and tests: in an app, handle the error.</summary>
    public T Unwrap() => _state == Success ? _value! : throw new StaquiaException(Describe(), _error);

    /// <inheritdoc />
    public bool Equals(Result<T, TError> other) =>
        _state == other._state
        && EqualityComparer<T?>.Default.Equals(_value, other._value)
        && EqualityComparer<TError?>.Default.Equals(_error, other._error);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Result<T, TError> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            return (_state * 397) ^ (_value?.GetHashCode() ?? 0) ^ ((_error?.GetHashCode() ?? 0) * 31);
        }
    }

    /// <summary>Whether both results are the same case with equal contents.</summary>
    public static bool operator ==(Result<T, TError> left, Result<T, TError> right) => left.Equals(right);

    /// <summary>Whether the results differ.</summary>
    public static bool operator !=(Result<T, TError> left, Result<T, TError> right) => !left.Equals(right);

    /// <summary><c>Ok(value)</c> or <c>Err(message)</c>.</summary>
    public override string ToString() => _state switch
    {
        Success => $"Ok({_value})",
        Failure => $"Err({_error})",
        _ => "Unset",
    };

    private string Describe() => _state == Failure ? $"{_error}" : "the result was never set (default)";
}
