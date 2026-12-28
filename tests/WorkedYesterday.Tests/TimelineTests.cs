using Engine;

namespace WorkedYesterday.Tests;

public class TimelineTests
{
    static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
    static readonly Guid Id = Guid.Parse("11111111-1111-1111-1111-111111111111");

    static Timeline Open() => new()
    {
        Screen = "safe",
        Checks = [new(Now.AddMinutes(-5), false), new(Now.AddHours(-3), true)]
    };

    [Fact]
    public void CorrectionReplaysAndDeclinedActionCannotBeForced()
    {
        var t = Open();
        Assert.True(t.Apply(new("change", Id, Name: "Backup upload started", Reversible: true, Preset: "upload"), Now, false));
        Assert.Empty(t.Evaluate(Now).Next);
        Assert.True(t.Apply(new("time", Id, At: Now.AddHours(-1), Ids: [1]), Now, false));
        Assert.Null(Assert.Single(t.PreviousRevisions).At);
        Assert.Equal([1], t.Evaluate(Now).Next);
        Assert.True(t.Apply(new("decline", Id, Ids: [1]), Now, false));
        Assert.Empty(t.Evaluate(Now).Next);
        Assert.False(t.Apply(new("undo", Id, Ids: [1]), Now, false));
    }

    [Fact]
    public void OnlyTheReportedSubsetIsReversed()
    {
        var t = Open();
        t.Changes = Enumerable.Range(1, 4).Select(i =>
            new Change(i, "Simulated", Now.AddHours(-1), 1, true, Delay: 30)).ToList();
        var group = t.Evaluate(Now).Next;
        Assert.Equal(2, group.Length);
        Assert.True(t.Apply(new("undo", Id, Ids: [group[0]]), Now, false));
        Assert.Equal(group[0], Assert.Single(t.Changes, c => c.Undone != null).Id);
        Assert.Equal(Now.AddMinutes(30), t.Evaluate(Now).WaitUntil);
    }

    [Fact]
    public void AnUnconfirmedOrBlockedHistoryCannotTeachThePlanner()
    {
        var example = Open();
        example.Changes = [new(1, "Router moved", Now.AddHours(-2), 8, false),
            new(2, "Backup upload started", Now.AddHours(-1), 1, true)];
        var t = Open();
        t.Learn([example]);
        Assert.Empty(t.Factors);
        example.Confirmed = example.Changes[1].Name;
        example.Screen = "blocked";
        t.Learn([example]);
        Assert.Empty(t.Factors);
        example.Screen = "safe";
        t.Learn([example]);
        Assert.Equal(2d / 3, t.Factors[example.Confirmed], 10);
        Assert.Equal(1d / 3, t.Factors[example.Changes[0].Name], 10);
    }

    [Fact]
    public void PresetMustMatchKindLabelAndExplicitConsent()
    {
        var t = Open();
        var command = new Command("change", Id, Name: "Backup upload started", Preset: "upload", At: Now.AddHours(-1));
        Assert.False(t.Apply(command with { Preset = "queue", Reversible = true }, Now, false));
        Assert.False(t.Apply(command with { Name = "Something else", Reversible = true }, Now, false));
        Assert.True(t.Apply(command, Now, false));
        Assert.Empty(t.Evaluate(Now).Next);
    }

    [Fact]
    public void RevisionsCountTowardLimitButCannotPreventStop()
    {
        var t = Open();
        Assert.True(t.Apply(new("change", Id, Name: "Other"), Now, false));
        t.PreviousRevisions.AddRange(Enumerable.Repeat(t.Changes[0], 497));
        Assert.False(t.Apply(new("time", Id, At: Now, Ids: [1]), Now, false));
        Assert.True(t.Apply(new("stop", Id), Now, false));
        Assert.Equal("blocked", t.Screen);
    }

    [Fact]
    public void CustomLabelCannotActivatePreset()
    {
        var t = Open();
        Assert.True(t.Apply(new("change", Id, Name: "Backup upload started", At: Now.AddHours(-1), Reversible: true), Now, false));
        Assert.Empty(t.Evaluate(Now).Next);
    }

    [Fact]
    public void CustomHistoryAllowsHandoffWithoutAnExperiment()
    {
        var t = Open();
        t.Kind = "Other";
        Assert.True(t.Apply(new("change", Id, Name: "Repair visit", At: Now.AddHours(-1), Reversible: true), Now, false));
        Assert.Empty(t.Evaluate(Now).Next);
        Assert.True(t.Apply(new("close", Id), Now, false));
        Assert.Null(t.Evaluate(Now).Winner);
        Assert.False(t.Apply(new("check", Id), Now, false));
    }
}
