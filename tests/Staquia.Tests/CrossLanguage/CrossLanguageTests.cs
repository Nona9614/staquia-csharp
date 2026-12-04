using static Nona9614.Staquia.Tests.CrossLanguage.Replay;

namespace Nona9614.Staquia.Tests.CrossLanguage;

/// <summary>Replays the operations recorded with the JavaScript library: C# must create the same strings (or the same
/// errors), like the Rust and Python libraries.</summary>
public sealed class CrossLanguageTests
{
    /// <summary>A recorded position, also when it reached the threshold (it is still valid).</summary>
    private static Position Parse(Staquia system, string text)
    {
        var result = system.Forge(text);
        return result.TryGetValue(out var position, out var error) ? position : ((ThresholdReachedError)error).Position;
    }

    private static PositionResult ReplayPosition(Staquia system, string operation, string a, string b) => operation switch
    {
        "start" => system.Start(),
        "forge" => system.Forge(a),
        "next" => system.Next(Parse(system, a)),
        "previous" => system.Previous(Parse(system, a)),
        "core" => system.Core(Parse(system, a), Parse(system, b)),
        "from" => system.FromDigits([.. a.Split(',').Select(Int)]),
        "mismatch" => system.Core(Parse(system, a), FixtureSystem(b).Start().Unwrap()),
        _ => throw new ArgumentException(operation),
    };

    [Fact(DisplayName = "positions_match_javascript: Every position of positions.tsv is the same string as in JavaScript")]
    public void Positions_Match_JavaScript()
    {
        var systems = new Dictionary<string, Staquia>();
        var failures = new List<string>();
        var total = 0;
        foreach (var row in Rows("positions.tsv"))
        {
            total++;
            if (!systems.TryGetValue(row[0], out var system))
            {
                systems[row[0]] = system = FixtureSystem(row[0]);
            }

            var actual = Encode(ReplayPosition(system, row[1], row[2], row[3]));
            if (actual != row[4])
            {
                failures.Add($"line {total}: system {row[0]} {row[1]}('{row[2]}', '{row[3]}') = '{actual}', JS '{row[4]}'");
            }
        }

        Assert.True(failures.Count == 0, $"{failures.Count} of {total} differ:\n" + string.Join("\n", failures.Take(20)));
        Assert.Equal(33_229, total);
    }

    [Fact(DisplayName = "lists_match_javascript: Every list operation of list.tsv gives the same result and state as in JavaScript")]
    public void Lists_Match_JavaScript()
    {
        var failures = new List<string>();
        var total = 0;
        var current = "";
        var items = new LexicalList<int, TaskRow>(Staquia.Default());
        foreach (var row in Rows("list.tsv"))
        {
            var (index, scenario, operation, arguments) = (row[0], row[1], row[2], row[3]);
            if (current != $"{index}/{scenario}")
            {
                current = $"{index}/{scenario}";
                items = new LexicalList<int, TaskRow>(FixtureSystem(index));
            }

            total++;
            var result = operation switch
            {
                "push" => Outcome(items.AddLast(new TaskRow(Int(arguments)))),
                "unshift" => Outcome(items.AddFirst(new TaskRow(Int(arguments)))),
                "delete" => Outcome(items.Remove(Int(arguments))),
                "move" => Move(items, arguments),
                "rebalance" => Affected(items.Rebalance()),
                "repair" => arguments.Split(',') is var parts && parts[1].Length > 0
                    ? Affected(items.Repair(Int(parts[0]), Int(parts[1])))
                    : Affected(items.Repair(Int(parts[0]))),
                "set" or "set_untrusted" => Affected(items.Load(
                    arguments.Length == 0 ? [] : arguments.Split(',').Select(text => text.Split(['='], 2)).Select(pair => new TaskRow(Int(pair[0]), pair[1])),
                    untrusted: operation == "set_untrusted")),
                _ => throw new ArgumentException(operation),
            };
            var state = State(items);
            if (result != row[4] || state != row[5])
            {
                failures.Add($"line {total}: system {index} scenario {scenario} {operation}({arguments})\n  C#: {result} [{state}]\n  JS: {row[4]} [{row[5]}]");
            }
        }

        Assert.True(failures.Count == 0, $"{failures.Count} of {total} differ:\n" + string.Join("\n", failures.Take(10)));
        Assert.Equal(12_712, total);
    }

    private static Staquia Noisy(string name, Noise noise) => name switch
    {
        "alphabet" => Staquia.Alphabet(noise: noise),
        "default" => Staquia.Default(noise: noise),
        "ascii" => Staquia.Ascii(noise: noise),
        "base36" => Staquia.Base36(noise: noise),
        "tiny" => Staquia.Create('!', 'a', 'z', 2, 4, 0, noise),
        _ => throw new ArgumentException(name),
    };

    /// <summary>The position of a result, also inside a warning (it is still valid).</summary>
    private static Position? Usable(PositionResult result) =>
        result.TryGetValue(out var position, out var error) ? position : error.IsWarning ? error.Position : null;

    [Fact(DisplayName = "noise_matches_javascript: Seeded noisy lists of noise.tsv give the same positions as in JavaScript")]
    public void Noise_Matches_JavaScript()
    {
        var failures = new List<string>();
        var total = 0;
        var current = "";
        var system = Staquia.Default();
        var items = new LexicalList<int, TaskRow>(system);
        Position? high = null;
        foreach (var row in Rows("noise.tsv"))
        {
            var (name, noiseName, scenario, seed, operation, arguments) = (row[0], row[1], row[2], row[3], row[4], row[5]);
            if (current != $"{name}/{noiseName}/{scenario}")
            {
                current = $"{name}/{noiseName}/{scenario}";
                Staquia.NoiseSeed(ulong.Parse(seed, global::System.Globalization.CultureInfo.InvariantCulture));
                system = Noisy(name, noiseName == "high" ? Noise.High : Noise.Low);
                items = new LexicalList<int, TaskRow>(system);
                high = null;
            }

            string result;
            switch (operation)
            {
                case "push":
                    result = Outcome(items.AddLast(new TaskRow(Int(arguments))));
                    break;
                case "unshift":
                    result = Outcome(items.AddFirst(new TaskRow(Int(arguments))));
                    break;
                case "delete":
                    result = Outcome(items.Remove(Int(arguments)));
                    break;
                case "move":
                    result = Move(items, arguments);
                    break;
                case "repair":
                    result = Affected(items.Repair(Int(arguments.TrimEnd(','))));
                    break;
                case "core":
                    var ids = arguments.Split(',').Select(Int).ToArray();
                    result = Encode(system.Core(items.Find(ids[0])!.Position, items.Find(ids[1])!.Position));
                    break;
                case "chain":
                    var core = system.Core(items.First!.Position, high ?? items.First.Next!.Position);
                    high = Usable(core);
                    result = Encode(core);
                    break;
                default:
                    throw new ArgumentException(operation);
            }

            if (operation != "chain")
            {
                high = null;
            }

            total++;
            var state = State(items);
            if (result != row[6] || state != row[7])
            {
                failures.Add($"line {total}: {name} {noiseName} {scenario} {operation}({arguments})\n  C#: {result} [{state}]\n  JS: {row[6]} [{row[7]}]");
            }
        }

        Assert.True(failures.Count == 0, $"{failures.Count} of {total} differ:\n" + string.Join("\n", failures.Take(10)));
        Assert.Equal(7_334, total);
    }
}
