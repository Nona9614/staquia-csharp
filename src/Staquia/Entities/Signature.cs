namespace Nona9614.Staquia;

/// <summary>The meaning of the digits of a system: its characters and the fixed length of <c>N</c>. Systems with the
/// same signature create compatible positions.</summary>
/// <param name="Zero">The character of the zero digit.</param>
/// <param name="First">The character of the digit <c>1</c>.</param>
/// <param name="Last">The character of the last digit, <c>base - 1</c>.</param>
/// <param name="Ln">The fixed length of <c>N</c>.</param>
/// <param name="Characters">The zero followed by every digit when the digits are not a range (a set), sorted by their
/// code; <see langword="null" /> for a range. A set that is a range is always stored as a range.</param>
internal sealed record Signature(char Zero, char First, char Last, int Ln, string? Characters = null);
