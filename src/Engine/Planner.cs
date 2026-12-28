namespace Engine;

public record Change(int Id, string Name, DateTimeOffset? At, int Minutes,
    bool Allowed, int Delay = 0, double Weight = 1, DateTimeOffset? Undone = null);
public record Check(DateTimeOffset At, bool Works);
public record Chance(int Id, string Name, double Probability);
public record Plan(string Status, Chance[] Ranking, int[] Next, double Gain = 0,
    DateTimeOffset? WaitUntil = null, int? Winner = null, bool Recheck = false, bool Conflict = false);

public static class Planner
{
    sealed class State(Change? change, int lag, double weight)
    {
        public Change? Cause => change;
        public double LogWeight = weight;
        public double P;
        public int Misses;
        public bool Broken(DateTimeOffset at) => change is null ||
            (at >= change.At!.Value.AddMinutes(lag) &&
             (change.Undone is null || at < change.Undone.Value.AddMinutes(lag)));
    }

    public static Plan Analyze(Change[] history, Check[] observations, DateTimeOffset now,
        bool safe, bool intermittent = false)
    {
        Plan Empty(string message) => new(message, [], []);
        if (!safe) return Empty("Stop troubleshooting and contact a qualified professional.");
        var checks = observations.OrderBy(x => x.At).ToArray();
        var bad = checks.FirstOrDefault(x => !x.Works);
        if (bad is null) return Empty("Record a broken check to start.");
        var good = checks.LastOrDefault(x => x.At < bad.At && x.Works);
        if (good is null) return Empty("Not enough evidence. Add the last working check.");
        if (history.Any(c => c.At == null || c.At == bad.At || c.At == good.At))
            return Empty("Clarify change times before ranking.");
        var suspects = history.Where(c => c.At > good.At && c.At < bad.At).OrderBy(c => c.Id).ToArray();
        if (suspects.Length == 0) return Empty("Not enough evidence. The cause may be unlogged.");
        var raw = suspects.Select(c => Math.Log(c.Weight) - Math.Log(2) * (bad.At - c.At!.Value).TotalDays / 7).ToArray();
        var peak = raw.Max();
        var logTotal = peak + Math.Log(raw.Sum(x => Math.Exp(x - peak)));
        List<State> states = [new(null, 0, Math.Log(.2))];
        for (int i = 0; i < suspects.Length; i++)
        {
            var c = suspects[i];
            int[] lags = c.Delay > 0 ? [0, c.Delay] : [0];
            foreach (int lag in lags) states.Add(new(c, lag, Math.Log(.8 / lags.Length) + raw[i] - logTotal));
        }
        double noise = intermittent ? .25 : .1;
        var mature = new List<Check>();
        DateTimeOffset? last = null;
        bool lastAcceptedWorks = false;
        var actions = suspects.Where(c => c.Undone.HasValue).ToArray();
        var ready = actions.Select(c => c.Undone!.Value.AddMinutes(c.Delay)).DefaultIfEmpty(bad.At).Max();
        foreach (var check in checks.Where(x => x.At >= bad.At))
        {
            bool changed = actions.Any(c => c.Undone > last && c.Undone <= check.At);
            if (!changed && last.HasValue && check.At < last.Value.AddMinutes(5)) continue;
            last = check.At;
            lastAcceptedWorks = check.Works;
            bool settled = !actions.Any(c => c.Undone <= check.At && c.Undone!.Value.AddMinutes(c.Delay) > check.At);
            if (settled) mature.Add(check);
            foreach (var s in states)
            {
                bool miss = s.Broken(check.At) == check.Works;
                if (miss && settled) s.Misses++;
                s.LogWeight += Math.Log(miss ? noise : 1 - noise);
            }
        }
        var maxLog = states.Max(s => s.LogWeight);
        double total = states.Sum(s => Math.Exp(s.LogWeight - maxLog));
        foreach (var s in states) s.P = Math.Exp(s.LogWeight - maxLog) / total;
        var ranks = states.GroupBy(s => s.Cause).Select(g => new Chance(g.Key?.Id ?? 0,
            g.Key?.Name ?? "Unlogged cause", g.Sum(s => s.P))).OrderByDescending(x => x.Probability).ToArray();
        if (mature.Count >= 4 && Tail(mature.Count, states.Min(s => s.Misses), noise) < .05)
            return new("No single change explains these checks.", ranks, [], Conflict: true);
        var lead = suspects.FirstOrDefault(c => c.Id == ranks[0].Id);
        if (actions.Length > 0)
        {
            var latest = actions.Max(c => c.Undone!.Value);
            // With cumulative reversals the last change alone and a combination can predict
            // exactly the same outcomes. A check between actions cannot exclude that combination.
            bool isolated = lead?.Undone != null && actions.Length == 1;
            var settledChecks = mature.Where(x => x.At >= ready).ToArray();
            if (settledChecks.TakeLast(2).Count(x => x.Works) == 2)
            {
                if (actions.Length > 1)
                    return new("Service recovered after several changes. A combination may be responsible. Not enough evidence for a single cause.", ranks, []);
                if (isolated && ranks[0].Probability >= .85 && ranks[0].Probability - ranks[1].Probability >= .25)
                    return new("Likely cause: " + lead!.Name, ranks, [], Winner: lead.Id);

                // Further successes can only redistribute mass between reversed and active causes.
                double reversed = ranks.Where(r => actions.Any(c => c.Id == r.Id)).Sum(r => r.Probability);
                if (!isolated || ranks[0].Probability <= .85 * reversed)
                    return new("Service recovered, but there is not enough evidence to isolate one cause.", ranks, []);
            }
            var nextCheck = last >= latest && last.Value.AddMinutes(5) > ready ? last.Value.AddMinutes(5) : ready;
            if (now < nextCheck) return new("Wait for an independent check.", ranks, [], WaitUntil: nextCheck);
            if (settledChecks.Length == 0 || lastAcceptedWorks)
                return new("Repeat the same check without changing anything else.", ranks, [], Recheck: true);
        }
        var options = ranks.Select(r => suspects.FirstOrDefault(c => c.Id == r.Id))
            .OfType<Change>().Where(c => c.Allowed && c.Undone is null).Take(12).ToArray();
        var best = Choose(ranks, [.. options, .. actions], noise);
        return best.ids.Length == 0 ? new("Not enough evidence. No useful safe reversal remains.", ranks, []) :
            new("Try one experiment", ranks, best.ids, best.gain);
    }

    public static (int[] ids, double gain) Choose(Chance[] ranks, Change[] options, double noise)
    {
        double best = 0, gain = 0;
        int[] ids = [];
        // Once settled, an undone cause predicts Works. All remaining active causes predict Broken.
        double settled = ranks.Where(r => r.Id != 0 && options.Any(c => c.Id == r.Id && c.Undone != null))
            .Sum(r => r.Probability);
        var eligible = options.Where(c => c.Allowed && c.Undone == null).Take(12).OrderBy(c => c.Id).ToArray();
        for (int mask = 1; mask < (1 << eligible.Length); mask++)
        {
            if (System.Numerics.BitOperations.PopCount((uint)mask) > 3) continue;
            var group = eligible.Where((_, i) => (mask & (1 << i)) != 0).ToArray();
            double mass = settled + group.Sum(c => ranks.Single(r => r.Id == c.Id).Probability);
            double info = Entropy(noise + (1 - 2 * noise) * mass) - Entropy(noise);
            double score = info / (1 + group.Sum(c => c.Minutes) + group.Max(c => c.Delay));
            if (info < .01 || score <= best) continue;
            best = score;
            gain = info;
            ids = group.Select(c => c.Id).ToArray();
        }
        return (ids, gain);
    }

    static double Entropy(double p) => -p * Math.Log2(p) - (1 - p) * Math.Log2(1 - p);
    static double Tail(int n, int k, double p)
    {
        double term = Math.Pow(1 - p, n), sum = 0;
        for (int i = 0; i <= n; i++)
        {
            if (i >= k) sum += term;
            term *= (n - i) * p / ((i + 1) * (1 - p));
        }
        return sum;
    }
}
