using System.Globalization;
using System.Text.Json;
using Engine;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int Seed = 28122026;
const int Budget = 10;
var start = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
string[] strata = ["Immediate", "Intermittent", "Delayed", "Irreversible", "Unlogged", "Two causes"];
string[] policies = ["Planner", "Newest", "Random"];
var output = args.FirstOrDefault() ?? ".artifacts/benchmark";
Directory.CreateDirectory(output);
var cases = strata.SelectMany((s, k) => Enumerable.Range(1, 200).Select(i => Generate(k * 200 + i, s))).ToArray();
File.WriteAllLines(Path.Combine(output, "inputs.jsonl"), cases.Select(c => JsonSerializer.Serialize(c)));
var results = cases.SelectMany(c => policies.Select(p => Run(c, p))).ToArray();
File.WriteAllLines(Path.Combine(output, "runs.jsonl"), results.Select(r => JsonSerializer.Serialize(r)));
var summary = new List<string> {
    "# Simulated troubleshooting benchmark",
    "",
    $"Seed {Seed}. {cases.Length} cases per strategy. Budget {Budget} observations after the opening failure.",
    "",
    "Counts use all cases in each row unless a denominator is shown. Top 1 covers the four single-cause strata. Correct counts only single-cause verdicts. A named verdict on an unlogged or dual fault is false.",
    "",
    "| Stratum | Policy | N | Mean checks | Median checks | Mean experiments | Median experiments | Changes undone | Rechecks | Mean minutes | Median minutes | Top 1 | Verdicts | Correct / issued | False | Abstain | Budget used | H0 first | Conflicts |",
    "|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|"
};
foreach (var stratum in strata.Append("All"))
    foreach (var policy in policies)
    {
        var a = results.Where(r => r.Policy == policy && (stratum == "All" || r.Stratum == stratum)).ToArray();
        var single = a.Where(r => r.Single).ToArray();
        int issued = a.Count(r => r.Winner.HasValue), correct = a.Count(r => r.Correct);
        string accuracy = issued == 0 ? "—" : $"{correct}/{issued}";
        string top = single.Length == 0 ? "—" : $"{single.Count(r => r.TopCorrect)}/{single.Length}";
        summary.Add($"| {stratum} | {policy} | {a.Length} | {a.Average(r => r.Checks):F2} | {Median(a.Select(r => r.Checks))} | {a.Average(r => r.Experiments):F2} | {Median(a.Select(r => r.Experiments))} | {a.Sum(r => r.Undone)} | {a.Sum(r => r.Checks - r.Experiments)} | {a.Average(r => r.Minutes):F2} | {Median(a.Select(r => r.Minutes))} | {top} | {issued} | {accuracy} | {issued - correct} | {a.Length - issued} | {a.Count(r => r.Checks == Budget)} | {a.Count(r => r.Leader == 0)} | {a.Count(r => r.Conflict)} |");
    }
summary.AddRange(["", "## Examples where the planner lost", "", "Each pair uses the same input and observation noise. The other strategy issued a correct verdict while the planner did not.", ""]);
foreach (var alternative in policies.Skip(1))
{
    var pairs = results.Chunk(3).Select(x => (planner: x[0], other: x.Single(y => y.Policy == alternative)))
        .Where(x => !x.planner.Correct && x.other.Correct).ToArray();
    summary.Add($"- {alternative} won this comparison in {pairs.Length} cases. Example IDs include {string.Join(", ", pairs.Take(5).Select(x => x.planner.Id))}.");
}
File.WriteAllLines(Path.Combine(output, "results.md"), summary);
foreach (var line in summary.Where(s => s.StartsWith("| All") || s.StartsWith("- "))) Console.WriteLine(line);

static double Median(IEnumerable<int> values)
{
    var sorted = values.Order().ToArray();
    return (sorted[(sorted.Length - 1) / 2] + sorted[sorted.Length / 2]) / 2.0;
}

Scenario Generate(int id, string stratum)
{
    var rng = new Random(Seed + id);
    int count = rng.Next(3, 11);
    var ids = Enumerable.Range(1, count).ToArray();
    rng.Shuffle(ids);
    int[] hidden = stratum switch
    {
        "Unlogged" => [],
        "Two causes" => ids[..2],
        _ => ids[..1]
    };
    int blocked = stratum == "Irreversible" ? hidden[0] : 0;
    var changes = Enumerable.Range(1, count).Select(i => new Change(i, "Change " + i,
        start.AddMinutes(-rng.Next(31, 7 * 24 * 60)), rng.Next(1, 11), i != blocked,
        stratum == "Delayed" ? 30 : 0, rng.Next(1, 3))).ToArray();
    rng.Shuffle(changes);
    rng.Shuffle(ids);
    var flips = Enumerable.Range(0, Budget).Select(_ => rng.NextDouble() < (stratum == "Intermittent" ? .25 : .10)).ToArray();
    return new(id, stratum, changes, hidden, ids, flips, [new(start.AddDays(-8), true), new(start, false)]);
}

RunResult Run(Scenario sample, string policy)
{
    var now = start;
    var changes = sample.Changes.ToArray();
    List<Check> checks = [.. sample.Opening];
    var trace = new List<Step>();
    Plan Analyze() => Planner.Analyze(changes, checks.ToArray(), now, true, sample.Stratum == "Intermittent");
    var p = Analyze();
    while (trace.Count < Budget && p.Winner == null)
    {
        if (p.WaitUntil is { } ready)
        {
            now = ready;
            p = Analyze();
        }
        bool repeat = p.Status.StartsWith("Repeat", StringComparison.Ordinal);
        if (p.Winner != null || (p.Next.Length == 0 && !repeat)) break;
        var eligible = changes.Where(c => c.Allowed && c.Undone == null).ToArray();
        int[] chosen = repeat ? [] : policy switch
        {
            "Planner" => p.Next,
            "Newest" => [eligible.OrderByDescending(c => c.At).ThenBy(c => c.Id).First().Id],
            "Random" => [sample.Order.First(i => eligible.Any(c => c.Id == i))],
            _ => throw new ArgumentException(policy)
        };
        var group = eligible.Where(c => chosen.Contains(c.Id)).ToArray();
        if (group.Length != chosen.Length) throw new InvalidOperationException("Ineligible reversal");
        now = now.AddMinutes(group.Sum(c => c.Minutes));
        changes = changes.Select(c => chosen.Contains(c.Id) ? c with { Undone = now } : c).ToArray();
        now = now.AddMinutes(1 + group.Select(c => c.Delay).DefaultIfEmpty().Max());
        // Only the simulator sees the hidden causes. Check after all selected reversals settle.
        bool recovered = sample.Hidden.Length > 0 && sample.Hidden.All(i =>
            changes.Single(c => c.Id == i).Undone is { } at && now >= at.AddMinutes(changes.Single(c => c.Id == i).Delay));
        bool works = recovered ^ sample.Flips[trace.Count];
        checks.Add(new(now, works));
        trace.Add(new(chosen, (int)(now - start).TotalMinutes, works));
        p = Analyze();
    }
    bool single = sample.Hidden.Length == 1;
    return new(sample.Id, sample.Stratum, policy, trace.Count, trace.Count(x => x.Ids.Length > 0),
        trace.Sum(x => x.Ids.Length), trace.LastOrDefault()?.Minute ?? 0, p.Ranking[0].Id, p.Winner,
        single, single && p.Ranking[0].Id == sample.Hidden[0], single && p.Winner == sample.Hidden[0],
        p.Status.StartsWith("No single", StringComparison.Ordinal), trace);
}

record Scenario(int Id, string Stratum, Change[] Changes, int[] Hidden, int[] Order, bool[] Flips, Check[] Opening);
record Step(int[] Ids, int Minute, bool Works);
record RunResult(int Id, string Stratum, string Policy, int Checks, int Experiments, int Undone, int Minutes,
    int Leader, int? Winner, bool Single, bool TopCorrect, bool Correct, bool Conflict, List<Step> Trace);
