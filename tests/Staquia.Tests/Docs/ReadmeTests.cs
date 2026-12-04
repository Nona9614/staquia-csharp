namespace Nona.Staquia.Tests.Docs;

/// <summary>A row of the README examples.</summary>
public sealed class TaskRow : IPositioned<int>
{
    public int Id { get; init; }

    public string Title { get; init; } = "";

    public string Position { get; set; } = "";
}

/// <summary>An entity that doesn't implement <see cref="IPositioned{TId}" />, like an EF Core entity.</summary>
public sealed class TaskEntity
{
    public int Id { get; set; }

    public int ListId { get; set; }

    public string Position { get; set; } = "";
}

/// <summary>Every example of the README, compiled and run: they must keep working as written (with
/// <c>Console.WriteLine</c> replaced by the output they print).</summary>
/// <summary>The class of the README's interfaces example.</summary>
public sealed class Ordering(IForger forger)
{
    public string? Between(Position before, Position after) =>
        forger.Core(before, after).TryGetValue(out var position, out _) ? position.ToString() : null;
}

public sealed class ReadmeTests
{
    [Fact(DisplayName = "readme_interfaces")]
    public void Interfaces()
    {
        var system = Staquia.Alphabet(noise: Noise.Off);
        var ordering = new Ordering(system);
        var start = system.Start().Unwrap();
        Assert.Equal("mmmmmn", ordering.Between(start, system.Next(start).Unwrap()));
    }

    [Fact(DisplayName = "readme_quick_start")]
    public void Quick_Start()
    {
        var output = new List<string>();
        var tasks = new LexicalList<int, TaskRow>(Staquia.Alphabet());

        // Every operation returns a Result: TryGetValue gives the value, or what failed
        foreach (var (id, title) in new[] { (1, "Write"), (2, "Review"), (3, "Publish") })
        {
            if (!tasks.AddLast(new TaskRow { Id = id, Title = title }).TryGetValue(out _, out var error))
            {
                output.Add(error.Message); // for example a repeated id
            }
        }

        // Moves "Publish" between "Write" and "Review": only its position changes, save this one row
        if (tasks.Move(3, after: 1, before: 2).TryGetValue(out var moved, out var moveError))
        {
            output.Add($"{moved.Value.Title} is the only row to save");
        }
        else
        {
            output.Add(moveError.Message); // for example a gap with no room left
        }

        Assert.Equal(["Publish is the only row to save"], output);
        Assert.Equal(["Write", "Publish", "Review"], tasks.Select(item => item.Value.Title));
        Assert.Equal([6, 7, 6], tasks.Select(item => item.Value.Position.Length));
    }

    [Fact(DisplayName = "readme_creating_a_system")]
    public void Creating_A_System()
    {
        // The alphabet: '!' is 0, 'a' is 1 and 'z' is 26, a base 27 system
        var alphabet = Staquia.Create('!', 'a', 'z', ln: 5, lz: 15, threshold: 0.15);
        Assert.Equal((27, 20, 17), (alphabet.Base, alphabet.MaxLength, alphabet.ThresholdLength));

        var settings = (Ln: 0, Lz: 15);
        if (Staquia.TryCreate('!', 'a', 'z', settings.Ln, settings.Lz, 0.15, out var system, out var error))
        {
            Assert.Fail($"{system} must not be created.");
        }
        else
        {
            Assert.Equal("The lengths must be ln >= 1, lz >= 1 and ln + lz <= 32 (got ln = 0, lz = 15).", error.Message);
        }

        // The digits without the vowels: '0' is the zero, base 22
        var noVowels = Staquia.FromCharacters("0bcdfghjklmnpqrstvwxyz", 5, 15, 0.15);
        Assert.Equal(22, noVowels.Base);
        Assert.Equal((6, Noise.High), (Staquia.UrlSafe(ln: 6, noise: Noise.High).Ln, Staquia.UrlSafe(ln: 6, noise: Noise.High).Noise));
    }

    [Fact(DisplayName = "readme_positions")]
    public void Positions()
    {
        var output = new List<string>();
        var system = Staquia.Create('!', 'a', 'z', 5, 15, 0.15);

        // Every function returns a Result: check it to get the position, or what failed
        if (system.Start().TryGetValue(out var start, out var error)
            && system.Next(start).TryGetValue(out var after, out error)
            && system.Core(start, after).TryGetValue(out var core, out error))
        {
            output.Add($"{start} {core} {after}");
        }
        else
        {
            output.Add(error.Message);
        }

        // From a stored string; shorter strings are completed with zeroes to the right
        var forged = system.Forge("xy");
        output.Add(forged.IsOk ? forged.Value.ToString() : forged.Error.Message);
        Assert.Equal(["mmmmm! mmmmmn mmmmn!", "xy!!!!"], output);
    }

    [Fact(DisplayName = "readme_results_and_errors")]
    public void Results_And_Errors()
    {
        var system = Staquia.Create('!', 'a', 'z', 5, 15, 0.15);
        var message = system.Forge("abC") switch
        {
            { IsOk: true } result => $"valid {result.Value}",
            { Error: InvalidCharacterError { Index: var index } } => $"not a digit at {index}",
            { Error: var other } => other.Message,
        };
        Assert.Equal("not a digit at 2", message);

        // A threshold warning still has a valid position: use it, and repair the list soon
        var position = system.Forge(new string('m', 17)) switch
        {
            { IsOk: true } result => result.Value,
            { Error: ThresholdReachedError warning } => warning.Position,
            _ => null,
        };
        Assert.Equal(new string('m', 17), position?.ToString());
    }

    [Fact(DisplayName = "readme_lexical_list")]
    public void Lexical_List()
    {
        var list = new LexicalList<int, TaskEntity>(
            Staquia.Ascii(),
            id: task => task.Id,
            position: task => task.Position,
            setPosition: (task, position) => task.Position = position);
        for (var i = 1; i <= 40; i++)
        {
            Assert.True(list.AddLast(new TaskEntity { Id = i }).IsOk);
        }

        // Fills the gap between 10 and 11 until a move fails, then the README repairs it
        var (id, after, before) = (0, 10, 11);
        var saved = new List<TaskEntity>();
        for (var next = 100; ; next++)
        {
            Assert.True(list.AddLast(new TaskEntity { Id = next }).IsOk);
            id = next;
            var result = list.Move(id, after, before);
            if (result.IsErr && result.Error.Kind == LexicalErrorKind.Position
                && list.Repair(after).TryGetValue(out var repaired, out _))
            {
                saved.AddRange(repaired.Select(item => item.Value)); // usually 17 rows or fewer, in one transaction
                result = list.Move(id, after, before);
                Assert.True(result.IsOk);
                break;
            }

            Assert.True(result.IsOk);
            after = id;
        }

        Assert.InRange(saved.Count, 1, 17);
    }

    [Fact(DisplayName = "readme_concurrent_edits")]
    public void Concurrent_Edits()
    {
        var system = Staquia.Default(noise: Noise.High);
        var start = system.Start();
        Assert.Equal(7, start.IsOk ? start.Value.Length : 0); // N and two random digits
    }
}
