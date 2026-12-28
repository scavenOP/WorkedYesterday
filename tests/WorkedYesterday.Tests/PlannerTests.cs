using Engine;

namespace WorkedYesterday.Tests;

// Simulated cases only. Time zero is the opening failure.
public class PlannerTests
{
    static readonly DateTimeOffset Zero = new(2026, 1, 10, 12, 0, 0, TimeSpan.Zero);
    static Check At(int minutes, bool works = true) => new(Zero.AddMinutes(minutes), works);
    static readonly Check[] Opening = [At(-600), At(0, false)];
    static readonly Change Upload = new(1, "Upload", Zero.AddHours(-2), 1, true);
    static readonly Change Other = new(2, "Other", Zero.AddHours(-1), 2, false);

    static Plan Replay(Change[] changes, params Check[] extra) =>
        Planner.Analyze(changes, [.. Opening, .. extra], Zero.AddHours(4), true);

    [Fact]
    public void WorkedExampleChoosesA()
    {
        Chance[] ranks = [new(1, "A", .4), new(2, "B", .3), new(3, "C", .2), new(0, "None", .1)];
        var pick = Planner.Choose(ranks, [Upload, Other with { Allowed = true }, Upload with { Id = 3, Minutes = 4 }], .1);
        Assert.Equal([1], pick.ids);
        Assert.Equal(.51246, pick.gain, 5);
    }

    [Fact]
    public void SimulatedUploadNeedsTwoIndependentSuccesses()
    {
        var first = Replay([Upload, Other]);
        Assert.Equal([1], first.Next);
        Assert.Equal(.2, first.Ranking.Single(x => x.Id == 0).Probability, 10);
        Change[] changed = [Upload with { Undone = Zero.AddMinutes(1) }, Other];
        var once = Replay(changed, At(2));
        var prior = first.Ranking.Single(x => x.Id == 1).Probability;
        Assert.Equal(prior * .9 / (prior * .9 + (1 - prior) * .1), once.Ranking[0].Probability, 10);
        Assert.Null(once.Winner);
        Assert.Null(Replay(changed, At(2), At(6)).Winner);
        Assert.Equal(1, Replay(changed, At(2), At(7)).Winner);
        Assert.Empty(Planner.Analyze([Upload, Other], Opening, Zero, false).Next);
    }

    [Fact]
    public void NoIndependentEvidenceFromDuplicateCheckEvenIfItContradicts()
    {
        Change[] c = [Upload with { Undone = Zero.AddMinutes(1) }, Other with { Allowed = true }];
        var independent = Replay(c, At(2, false));
        Assert.Equal([2], independent.Next);
        var duplicate = Replay(c, At(2, false), At(3));
        Assert.Equal(independent.Ranking, duplicate.Ranking);
        Assert.Equal(independent.Next, duplicate.Next);
    }

    [Fact]
    public void MatureCheckNeededAfterDelayedUndo()
    {
        Change[] c = [Upload with { Delay = 30, Undone = Zero.AddMinutes(1) }];
        var early = Planner.Analyze(c, [.. Opening, At(2)], Zero.AddMinutes(3), true);
        Assert.Equal(Zero.AddMinutes(31), early.WaitUntil);
        Assert.Null(Replay(c, At(2), At(31)).Winner);
        Assert.Equal(1, Replay(c, At(2), At(31), At(36)).Winner);
    }

    [Fact]
    public void EarlyFailureCannotAuthorizeAnotherReversal()
    {
        Change[] changes = [Upload with { Delay = 30, Undone = Zero.AddMinutes(1) }, Other with { Allowed = true }];
        var early = Replay(changes, At(2, false));
        Assert.Empty(early.Next);
        Assert.Null(early.Winner);
        var settled = Replay(changes, At(2, false), At(31, false));
        Assert.Equal([2], settled.Next);
        Assert.True(settled.Ranking.Single(r => r.Id == 2).Probability > early.Ranking.Single(r => r.Id == 2).Probability);
    }

    [Fact]
    public void SeparateUndoTimesDoNotProveWhichActionHelped()
    {
        Change[] changes = [Upload with { Undone = Zero.AddMinutes(1), Weight = 100 },
            Other with { Allowed = true, Undone = Zero.AddMinutes(2) }];
        var plan = Replay(changes, At(3), At(8));
        Assert.Equal(1, plan.Ranking.Sum(x => x.Probability), 10);
        Assert.Contains(plan.Ranking, x => x.Id == 0);
        Assert.True(plan.Ranking[0].Probability > .85);
        Assert.Null(plan.Winner);
        Assert.Empty(plan.Next);
        Assert.Empty(Planner.Analyze(changes, Opening, Zero, false).Next);
    }

    [Fact]
    public void NoisyCaseCanRequestExtraConfirmationWhenItWouldResolveUncertainty()
    {
        Change[] history = [Upload with { Undone = Zero.AddMinutes(1), Weight = .5 }, Other];
        Plan After(params Check[] extra) => Planner.Analyze(history, [.. Opening, .. extra], Zero.AddHours(1), true, true);
        var uncertain = After(At(2), At(7));
        Assert.True(uncertain.Recheck);
        Assert.Null(uncertain.Winner);
        Assert.Equal(1, After(At(2), At(7), At(12)).Winner);
    }

    [Fact]
    public void CumulativeReversalsCannotDistinguishLastCauseFromCombination()
    {
        Change[] changes = [Upload with { Undone = Zero.AddMinutes(1) },
            Other with { Allowed = true, Undone = Zero.AddMinutes(8), Weight = 12 }];
        var p = Replay(changes, At(2, false), At(9), At(14));
        Assert.True(p.Ranking[0].Probability > .85);
        Assert.Null(p.Winner);
        Assert.Contains("combination", p.Status);
        Assert.Empty(p.Next);
    }

    [Fact]
    public void GroupRecoveryDoesNotProveOneCause()
    {
        var undo = Zero.AddMinutes(1);
        var p = Replay([Upload with { Undone = undo, Weight = 100 }, Other with { Allowed = true, Undone = undo }], At(2), At(7));
        Assert.True(p.Ranking[0].Probability > .85);
        Assert.Null(p.Winner);
        Assert.Empty(p.Next);
    }

    [Fact]
    public void GroupCanBeatSinglesWhenWaitIsShared()
    {
        var group = Enumerable.Range(1, 4).Select(i => Upload with { Id = i, Delay = 30 }).ToArray();
        Assert.Equal(2, Replay(group).Next.Length);
    }

    [Fact]
    public void RepeatedUnexpectedSuccessesFlagModelConflict()
    {
        var p = Replay([Upload], At(5), At(10), At(15));
        Assert.Contains("No single change", p.Status);
        Assert.Null(p.Winner);
        Assert.Empty(p.Next);
    }

    [Fact]
    public void MissingTimeBaselineAndIrreversibleChangesCannotTriggerUndo()
    {
        Assert.Empty(Replay([Upload with { At = null }]).Next);
        Assert.Empty(Replay([Upload with { At = Zero }]).Next);
        Assert.Empty(Replay([Upload with { At = Zero.AddMinutes(1) }]).Next);
        Assert.Empty(Planner.Analyze([Upload], [At(0, false)], Zero, true).Next);
        Assert.Empty(Replay([Other]).Next);
        Assert.Empty(Replay([]).Next);
    }

    [Fact]
    public void GeneratedHistoriesPreserveMassEligibilityAndPermutationInvariance()
    {
        const int seed = 28122026;
        var random = new Random(seed);
        for (int sample = 0; sample < 500; sample++)
        {
            var input = Enumerable.Range(1, random.Next(2, 16)).Select(id => new Change(id, "Synthetic",
                Zero.AddMinutes(-random.Next(1, 599)), random.Next(1, 11), random.Next(2) == 1,
                random.Next(2) * 30, .1 + random.NextDouble() * 5)).ToArray();
            var a = Replay(input);
            var b = Planner.Analyze(input.Reverse().ToArray(), Opening.Reverse().ToArray(), Zero.AddHours(4), true);
            Assert.Equal(1, a.Ranking.Sum(x => x.Probability), 10);
            Assert.Contains(a.Ranking, x => x.Id == 0);
            Assert.All(a.Ranking, x => Assert.InRange(x.Probability, 0, 1));
            Assert.InRange(a.Next.Length, 0, 3);
            Assert.All(a.Next, id => Assert.True(input.Single(c => c.Id == id).Allowed, $"seed={seed} sample={sample}"));
            Assert.Equal(a.Next, b.Next);
            Assert.Equal(a.Ranking, b.Ranking);
            if (a.Next.Length > 0)
            {
                var applied = input.Select(c => a.Next.Contains(c.Id) ? c with { Undone = Zero.AddMinutes(1) } : c).ToArray();
                Check[] post = [At(31, random.Next(2) == 0), At(36, random.Next(2) == 0)];
                var ordered = Replay(applied, post);
                var reversed = Replay(applied.Reverse().ToArray(), post.Reverse().ToArray());
                Assert.Equal(ordered, reversed with { Ranking = ordered.Ranking, Next = ordered.Next });
                Assert.Equal(ordered.Ranking, reversed.Ranking);
                Assert.Equal(ordered.Next, reversed.Next);
                Assert.Equal(1, ordered.Ranking.Sum(x => x.Probability), 10);
                Assert.Empty(ordered.Next.Intersect(a.Next));
            }
            Assert.Empty(Planner.Analyze(input, Opening, Zero, false).Next);
        }
    }
}
