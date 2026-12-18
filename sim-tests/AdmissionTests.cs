using InheritTheWinter.Sim;
using InheritTheWinter.Browser;
using System.Text.Json;

namespace InheritTheWinter.SimTests;

public static class AdmissionTests
{
    private static Simulation Meeting(string id = "peaceful-year")
    {
        Simulation sim = Play.Start(1, id);
        Play.Winter(sim, "adequate,adequate,adequate", "r6");
        return sim;
    }

    private static void Unchanged(Simulation sim, Func<CommandResult> send, string reason)
    {
        string before = Play.Snapshot(sim);
        Play.Rejected(send(), reason, reason);
        Check.Same(before, Play.Snapshot(sim), reason + " leaves every fact and readout alone");
    }

    public static void TheKeeperCanPromiseAHearingButNeverItsResult()
    {
        Simulation sim = Meeting();
        Unchanged(sim, () => sim.MakePromise("r6", "admission", "q1"), "hearing-unavailable");
        Unchanged(sim, () => sim.MakePromise("r5", "call-vote", "q1"), "hearing-unavailable");
        Play.Accepted(sim.MakePromise("r6", "call-vote", "q1"), "give Nico a hearing");
        Unchanged(sim, () => sim.MakePromise("r6", "call-vote", "q1"), "hearing-unavailable");
        PromiseReadout p = sim.Ledger().Promises.Single();
        Check.Same("r6", p.Beneficiaries.Single(), "sponsor");
        Check.Same(12, p.YearDue, "by next meeting");
        Check.That(p.Line.Contains("Voss") && p.Kind == "call-vote" && p.Binds == "office", "testable hearing");
        Play.Accepted(sim.CloseReckoning(), "a future promise does not require a vote now");
        var entries = sim.Chronicle().Years.Single().Entries;
        Check.That(entries.Single(e => e.Kind == "hearing").Line.Contains("Voss") &&
            !entries.Any(e => e.Kind == "quiet-reckoning"), "record pledge even without a vote");
        Check.Same("open", sim.Ledger().Promises.Single().State, "no hearing yet");
        Check.That(Simulation.Replay(sim.RunRecord().ToText()).Matches, "promise alone replays");
    }

    public static void ProposalUsesOneSlotAndWaitsForOneVote()
    {
        Simulation sim = Meeting("good-winter");
        Unchanged(sim, () => sim.CallVote("q1"), "vote-unavailable");
        Unchanged(sim, () => sim.TableProposal("admission", "q9"), "proposal-unavailable");
        Play.Accepted(sim.TableProposal("admission", "q1"), "take the last slot");
        Check.Same(3, sim.VoteResult()!.Slot, "third slot");
        Unchanged(sim, () => sim.TableProposal("admission", "q1"), "proposal-unavailable");
        Unchanged(sim, () => sim.CallVote("q2"), "vote-unavailable");
        foreach (var i in sim.Agenda().Items) Play.Accepted(sim.AnswerItem(i.Id, "refuse"), "answer");
        Unchanged(sim, sim.CloseReckoning, "vote-pending");
        Play.Accepted(sim.CallVote("q1"), "hear residents");
        Unchanged(sim, () => sim.CallVote("q1"), "vote-unavailable");
        string fixedBallots = sim.VoteResult()!.Result;
        Play.Accepted(sim.CloseReckoning(), "close");
        Check.Same(fixedBallots, sim.VoteResult()!.Result, "closing cannot recalculate votes");
        Check.That(Simulation.Replay(sim.RunRecord()).Matches, "vote replays");
        sim = Play.Start(1, "good-winter");
        Play.Winter(sim, "cold,cold,cold", "none");
        Check.Same(3, sim.Agenda().Items.Count, "three prior demands");
        Unchanged(sim, () => sim.TableProposal("admission", "q1"), "agenda-full");
    }

    public static void DirectedTrustAndTheMajorityCanBeChecked()
    {
        Simulation sim = Meeting();
        Check.Same(7, sim.Dials("r7").Count, "all others");
        Check.Same(45, sim.Dials("r7").Single(t => t.Toward == "r6").Trust, "toward Nico");
        Check.Same(50, sim.Dials("r6").Single(t => t.Toward == "r7").Trust, "reverse");
        Check.Same(0, sim.Dials("r99").Count, "unknown");
        Play.Accepted(sim.TableProposal("admission", "q1"), "propose");
        Play.Accepted(sim.CallVote("q1"), "vote");
        var result = sim.VoteResult()!;
        Check.Same("r1,r2,r4,r5,r6,r7", string.Join(",", result.Ballots.Select(b => b.Resident)), "eligible voters once each");
        foreach (var b in result.Ballots)
        {
            Check.Same(b.Loyalty + b.Trust + b.Values + b.Heat + b.Ambition, b.Total, "total");
            Check.Same(b.Total > 0, b.Yes, "choice");
            Check.That(b.Line.Contains(b.Yes ? "votes yes" : "votes no"), "line");
        }
        Check.Same(3, result.Ballots.Count(b => b.Yes), "three votes for");
        Check.That(!result.Passed && result.Result.Contains("tie"), "tie fails");
        Play.Reckon(sim);
        var entries = sim.Chronicle().Years.Single().Entries;
        Check.That(entries.Any(e => e.Kind == "admission" && e.Line == result.Result) && !entries.Any(e => e.Kind == "quiet-reckoning"), "a vote ends the streak");
    }

    public static void AChangeInQuartersCanChangeTheVote()
    {
        var sim = Play.Start(1, "peaceful-year");
        Play.Winter(sim, "adequate,adequate,warm", "r6");
        Play.Accepted(sim.TableProposal("admission", "q1"), "propose");
        Play.Accepted(sim.CallVote("q1"), "vote");
        var result = sim.VoteResult()!;
        Check.That(result.Passed && result.Ballots.Count(b => b.Yes) == 4, "four to two with warm Lindqvist quarters");
        var hanna = result.Ballots.Single(b => b.Resident == "r7");
        Check.That(hanna.Loyalty == 3 && hanna.Total == 1, "the warmer offer moved Hanna across the line");
        Play.Reckon(sim);
        Check.That(Simulation.Replay(sim.RunRecord()).Matches, "majority replays");
    }

    public static void TheBrowserCanCallAndReadTheVote()
    {
        var bridge = new Bridge();
        bridge.StartRun("peaceful-year", 1);
        foreach (var home in new[] { "h1", "h2", "h3" }) bridge.SetHeat(home, "adequate");
        bridge.SealDoors();
        bridge.ResolveWinter();
        bridge.MakePromise("r6", "call-vote", "q1");
        bridge.TableProposal("admission", "q1");
        bridge.CallVote("q1");
        using var doc = JsonDocument.Parse(bridge.VoteResult());
        Check.That(doc.RootElement.GetProperty("held").GetBoolean(), "held");
        Check.Same(6, doc.RootElement.GetProperty("ballots").GetArrayLength(), "every vote delivered");
        using var dials = JsonDocument.Parse(bridge.Dials("r2"));
        Check.Same(7, dials.RootElement.GetArrayLength(), "directed relationships");
    }

    public static void EarlyHearingIsKeptAtCloseRegardlessOfResult()
    {
        foreach (bool pass in new[] { false, true })
        {
            var sim = Play.Start(1, "peaceful-year");
            Play.Winter(sim, pass ? "adequate,adequate,warm" : "adequate,adequate,adequate", "r6");
            Play.Accepted(sim.MakePromise("r6", "call-vote", "q1"), "pledge");
            Play.Accepted(sim.TableProposal("admission", "q1"), "table");
            Unchanged(sim, sim.CloseReckoning, "vote-pending");
            Play.Accepted(sim.CallVote("q1"), "vote");
            var vote = sim.VoteResult()!;
            Check.Same(pass, vote.Passed, "outcome");
            if (!pass) Check.That(vote.Ballots.Any(b => b.Total == 0 && !b.Yes && b.Line.Contains("zero counts as no")), "zero explained");
            Check.Same("open", sim.Ledger().Promises.Single().State, "settle at close");
            Play.Accepted(sim.CloseReckoning(), "close");
            var p = sim.Ledger().Promises.Single();
            Check.That(p.State == "kept" && p.YearSettled == 11 && p.YearDue == 12, "kept early with original deadline");
            Check.That(sim.Ledger().Line.Contains("Still open: 0") && !p.Line.Contains("year 12"), "no stale deadline");
            Check.That(sim.Chronicle().Years.Single().Entries.Count(e => e.Kind == "hearing") == 1, "one pledge");
            Check.That(Simulation.Replay(sim.RunRecord()).Matches, "settlement replays");
        }
    }
}
