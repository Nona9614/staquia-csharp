namespace Nona.Staquia;

/// <summary>
/// Creates and reads positions. <see cref="Staquia" /> implements it; depend on this interface to swap the system in
/// your own code (a fake in your tests, a decorator that logs). Every method returns a <see cref="Result{T, TError}" />
/// with the position or the reason it could not be created.
/// </summary>
public interface IForger
{
    /// <summary>The first position of a list: the middle digit repeated in the whole <c>N</c>.</summary>
    PositionResult Start();

    /// <summary>The position right after another: <c>N + 1</c>, so stacking never makes positions longer.</summary>
    PositionResult Next(Position reference);

    /// <summary>The position right before another: <c>N - 1</c>.</summary>
    PositionResult Previous(Position reference);

    /// <summary>A position between two others, in either order.</summary>
    PositionResult Core(Position before, Position after);

    /// <summary>The position of a string, checking that every character is a digit of the system. Check positions
    /// coming from outside (an API, a form, the database) with it; a short string is completed with zeroes.</summary>
    PositionResult Forge(string text);

    /// <summary>The position of its digits (<see cref="Position.Digits" />), <c>N</c> followed by <c>Z</c>, the most
    /// significant first.</summary>
    PositionResult FromDigits(IReadOnlyList<int> digits);
}
