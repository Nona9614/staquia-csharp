namespace Nona9614.Staquia.Tests;

/// <summary>The package itself: its version and the limits shared with the other languages.</summary>
public sealed class PackageTests
{
    [Fact]
    public void Version_Is_The_Package_Version()
    {
        var version = typeof(Constants).Assembly.GetName().Version;
        Assert.Equal(new System.Version(0, 1, 0, 0), version);
    }

    [Fact]
    public void Max_Length_Is_The_Same_As_The_Other_Languages()
    {
        Assert.Equal(32, Constants.MaxLength);
    }
}
