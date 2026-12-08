namespace Nona.Staquia;

// The helpers of Rust's Result. Each one runs on its own case and passes the other one along unchanged. A default
// result was never set: the helpers that need its error throw, like Match.
public readonly partial struct Result<T, TError>
{
    /// <summary>Changes the value of an Ok with <paramref name="map" />; an Err is passed along.</summary>
    /// <example><code>
    /// var text = system.Next(position).Map(next => next.ToString()); // Result&lt;string, PositionError&gt;
    /// </code></example>
    public Result<TNew, TError> Map<TNew>(Func<T, TNew> map)
    {
        Require(map, nameof(map));
        return _state == Success ? Result<TNew, TError>.Ok(map(_value!)) : Result<TNew, TError>.Err(Error);
    }

    /// <summary>Changes the error of an Err with <paramref name="map" />, like into an error of your app; an Ok is
    /// passed along.</summary>
    /// <example><code>
    /// var position = system.Forge(input).MapErr(error => new SettingsError(error.Message));
    /// </code></example>
    public Result<T, TNewError> MapErr<TNewError>(Func<TError, TNewError> map)
    {
        Require(map, nameof(map));
        return _state == Success ? Result<T, TNewError>.Ok(_value!) : Result<T, TNewError>.Err(map(Error));
    }

    /// <summary>Calls the next operation that can fail with the value of an Ok; an Err is passed along and
    /// <paramref name="next" /> is not called.</summary>
    /// <example><code>
    /// var second = system.Start().AndThen(system.Next); // stops at the first error
    /// </code></example>
    public Result<TNew, TError> AndThen<TNew>(Func<T, Result<TNew, TError>> next)
    {
        Require(next, nameof(next));
        return _state == Success ? next(_value!) : Result<TNew, TError>.Err(Error);
    }

    /// <summary>Recovers from the error of an Err with an operation that can fail; an Ok is passed along and
    /// <paramref name="recover" /> is not called.</summary>
    public Result<T, TNewError> OrElse<TNewError>(Func<TError, Result<T, TNewError>> recover)
    {
        Require(recover, nameof(recover));
        return _state == Success ? Result<T, TNewError>.Ok(_value!) : recover(Error);
    }

    /// <summary>The value of an Ok, or <paramref name="fallback" />, without throwing.</summary>
    public T UnwrapOr(T fallback) => _state == Success ? _value! : fallback;

    /// <summary>The value of an Ok, or what <paramref name="fallback" /> makes from the error, without
    /// throwing.</summary>
    public T UnwrapOrElse(Func<TError, T> fallback)
    {
        Require(fallback, nameof(fallback));
        return _state == Success ? _value! : fallback(Error);
    }

    /// <summary>Whether the result is an Ok and <paramref name="predicate" /> is true for its value.</summary>
    public bool IsOkAnd(Func<T, bool> predicate)
    {
        Require(predicate, nameof(predicate));
        return _state == Success && predicate(_value!);
    }

    /// <summary>Whether the result is an Err and <paramref name="predicate" /> is true for its error.</summary>
    /// <example><code>
    /// if (system.Next(position).IsErrAnd(error => error is SystemOverflowError)) Repair();
    /// </code></example>
    public bool IsErrAnd(Func<TError, bool> predicate)
    {
        Require(predicate, nameof(predicate));
        return _state == Failure && predicate(_error!);
    }

    /// <summary>Calls <paramref name="action" /> with the value of an Ok, like to log it, and returns the same
    /// result.</summary>
    public Result<T, TError> Inspect(Action<T> action)
    {
        Require(action, nameof(action));
        if (_state == Success)
        {
            action(_value!);
        }

        return this;
    }

    /// <summary>Calls <paramref name="action" /> with the error of an Err, like to log it, and returns the same
    /// result.</summary>
    public Result<T, TError> InspectErr(Action<TError> action)
    {
        Require(action, nameof(action));
        if (_state == Failure)
        {
            action(_error!);
        }

        return this;
    }

    private static void Require(object function, string name)
    {
#if NETSTANDARD2_0
        if (function is null)
        {
            throw new ArgumentNullException(name);
        }
#else
        ArgumentNullException.ThrowIfNull(function, name);
#endif
    }
}
