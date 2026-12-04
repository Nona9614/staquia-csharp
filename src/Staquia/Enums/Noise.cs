namespace Nona9614.Staquia;

/// <summary>
/// How many random digits end every new position, so two clients moving an item into the same gap at the same time
/// rarely get the same position: <see cref="Off" /> 0, <see cref="Low" /> 1 and <see cref="High" /> 2.
/// </summary>
/// <remarks>The digits are taken from <c>lz</c>, which must leave at least 2 for the order. The presets have
/// <see cref="Low" />; <c>Create</c> and <c>FromCharacters</c> have <see cref="Off" /> unless it is passed.</remarks>
public enum Noise
{
    /// <summary>No random digits: the same positions every time.</summary>
    Off,

    /// <summary>One random digit (1 in 1,026 for two clients on the default system).</summary>
    Low,

    /// <summary>Two random digits (1 in about a million for two clients on the default system).</summary>
    High,
}
