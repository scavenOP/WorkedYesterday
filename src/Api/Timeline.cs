using Engine;

public class Timeline
{
    // A positive text match can block an experiment. Text alone never authorizes one.
    public static bool Hazard(string? text) => text != null &&
        System.Text.RegularExpressions.Regex.IsMatch(text,
            @"\b(gas|sparks?|sparking|burning|smoke|brakes?|steering|medical|symptoms?|breaker|electric shock)\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase |
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    public string Kind { get; set; } = "Wi-Fi";
    public string Screen { get; set; } = "pending";
    public bool Intermittent { get; set; }
    public bool Closed { get; set; }
    public DateTimeOffset? Clock { get; set; }
    public List<Change> Changes { get; set; } = [];
    public List<Check> Checks { get; set; } = [];
    public List<int> Declined { get; set; } = [];
    public string? Confirmed { get; set; }
    public Dictionary<string, double> Factors { get; set; } = new();
    public List<Change> PreviousRevisions { get; set; } = [];

    public void Learn(IEnumerable<Timeline> history)
    {
        var prior = history.Where(t => t.Kind == Kind && t.Confirmed != null && t.Screen == "safe").ToArray();
        foreach (var name in prior.SelectMany(t => t.Changes).Select(c => c.Name).Distinct())
        {
            int exposed = prior.Count(t => t.Changes.Any(c => c.Name == name));
            Factors[name] = (1.0 + prior.Count(t => t.Confirmed == name)) / (2 + exposed);
        }
    }
    public static Timeline Sample(DateTimeOffset now) => new()
    {
        Screen = "safe",
        Clock = now,
        Checks = [new(now.AddHours(-5), true), new(now.AddMinutes(-10), false)],
        Changes = [new(1,"Router moved",now.AddHours(-3),8,false),
            new(2,"Backup upload started",now.AddHours(-1),1,true,0,2)]
    };

    public Plan Evaluate(DateTimeOffset now)
    {
        if (Screen == "pending") return new("Complete the safety check.", [], []);
        var p = Planner.Analyze(Changes.Select(c => c with { Allowed = c.Allowed && !Declined.Contains(c.Id) }).ToArray(),
            Checks.ToArray(), Clock ?? now, Screen == "safe", Intermittent);
        if (Closed) return p with { Next = [], WaitUntil = null, Status = p.Winner != null ? p.Status : "Closed without a verdict." };
        return p;
    }

    public bool Apply(Command cmd, DateTimeOffset now, bool demo)
    {
        if (cmd.Op == "stop") { Screen = "blocked"; Closed = false; return true; }
        if (Screen == "blocked" || Closed) return false;
        if (cmd.Op == "change" && Hazard(cmd.Name)) { Screen = "blocked"; return true; }
        if (cmd.Op == "confirm" && !demo && Evaluate(now).Winner is int winner)
        {
            Confirmed = Changes.Single(c => c.Id == winner).Name;
            Closed = true;
            return true;
        }
        if (cmd.Op == "close") { Closed = true; return true; }
        if (cmd.Op == "safe" && !demo) { Screen = "safe"; return true; }
        if (Screen != "safe" || Changes.Count + Checks.Count + PreviousRevisions.Count >= 500) return false;
        var at = cmd.At ?? now;
        if (at > now || at.Year < 1900) return false;
        switch (cmd.Op)
        {
            case "change" when !demo:
                if (string.IsNullOrWhiteSpace(cmd.Name) || cmd.Name.Length > 80 || cmd.Minutes is < 1 or > 120) return false;
                string? label = (Kind, cmd.Preset) switch
                {
                    ("Wi-Fi", "upload") => "Backup upload started",
                    ("Wi-Fi", "stream") => "Video stream started",
                    ("Printer", "queue") => "Print queue paused",
                    _ => null
                };
                bool preset = label != null;
                if (cmd.Preset != null && label != cmd.Name) return false;
                Changes.Add(new(Changes.Count + 1, cmd.Name, cmd.At, cmd.Minutes, preset && cmd.Reversible,
                    cmd.Kind == "slow" ? 30 : 0, (preset ? 2 : 1) * Factors.GetValueOrDefault(cmd.Name, .5)));
                return true;
            case "time" when !demo && cmd.Ids is [int id] && cmd.At != null:
                int index = Changes.FindIndex(c => c.Id == id && c.Undone == null);
                if (index < 0) return false;
                PreviousRevisions.Add(Changes[index]);
                Changes[index] = Changes[index] with { At = at };
                return true;
            case "check":
                if (demo)
                {
                    Clock = Clock!.Value.AddMinutes(5);
                    Checks.Add(new(Clock.Value, Changes[1].Undone != null));
                }
                else Checks.Add(new(at, cmd.Works));
                return true;
            case "decline":
            case "undo":
                var plan = Evaluate(now);
                if (cmd.Ids is not { Length: > 0 and <= 3 } ids || ids.Distinct().Count() != ids.Length ||
                    ids.Any(i => !plan.Next.Contains(i))) return false;
                if (cmd.Op == "decline") Declined.AddRange(ids);
                else
                {
                    if (demo) Clock = Clock!.Value.AddMinutes(1);
                    Changes = Changes.Select(c => ids.Contains(c.Id) ? c with { Undone = Clock ?? now } : c).ToList();
                }
                return true;
            default: return false;
        }
    }
}
