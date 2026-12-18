using System.Reflection;
using System.Runtime.CompilerServices;
using InheritTheWinter.Sim;

namespace InheritTheWinter.SimTests;

/// <summary>Determinism, the checksum and the replay record (docs/CONTRACT.md, "Replay record").</summary>
public static class ReplayTests
{
    public static void TheChecksumAlgorithmGivesItsPublishedAnswers()
    {
        // FNV-1a, 64-bit: the test values from the algorithm's own reference pages.
        Check.Same("cbf29ce484222325", Fnv1a64.Hex(""), "the empty text");
        Check.Same("af63dc4c8601ec8c", Fnv1a64.Hex("a"), "the letter a");
        Check.Same("85944171f73967e8", Fnv1a64.Hex("foobar"), "foobar");
    }

    public static void TheSameSeedAndCommandsGiveTheSameRun()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            Simulation first = Play.Start(seed);
            Simulation second = Play.Start(seed);
            Check.Same(Play.Snapshot(first), Play.Snapshot(second), $"seed {seed}: at the start");
            Play.Heat(first, "adequate,cold,warm");
            Play.Heat(second, "adequate,cold,warm");
            Play.Accepted(first.SealDoors(), "SealDoors");
            Play.Accepted(second.SealDoors(), "SealDoors");
            Check.Same(Play.Snapshot(first), Play.Snapshot(second), $"seed {seed}: after the Sealing");
            Play.Accepted(first.ResolveWinter(), "ResolveWinter");
            Play.Accepted(second.ResolveWinter(), "ResolveWinter");
            Check.Same(Play.Snapshot(first), Play.Snapshot(second), $"seed {seed}: after Winter");
        }
    }

    public static void ADifferentSeedGivesADifferentWinter()
    {
        var winters = new SortedSet<string>(StringComparer.Ordinal);
        var checksums = new SortedSet<string>(StringComparer.Ordinal);
        for (int seed = 1; seed <= 20; seed++)
        {
            Simulation sim = Play.Start(seed);
            WinterReportReadout report = Play.Winter(sim, "adequate,cold,warm");
            winters.Add(string.Join(",", report.Harms.Select(harm => $"{harm.Resident}:{harm.Days}")));
            checksums.Add(sim.Run().Checksums[1].Checksum);
        }
        Check.That(winters.Count >= 15, $"twenty seeds gave only {winters.Count} different winters");
        Check.Same(20, checksums.Count, "twenty seeds give twenty Winter checksums, because the seed is part of the state");
    }

    public static void TheChecksumFollowsEverythingThatCanMatterLater()
    {
        string Sealing(string levels, string apprentice, int seed = 5)
        {
            Simulation sim = Play.Start(seed);
            Play.Heat(sim, levels);
            Play.Accepted(sim.AssignApprentice(apprentice), "AssignApprentice");
            Play.Accepted(sim.SealDoors(), "SealDoors");
            return sim.Run().Checksums[0].Checksum;
        }
        string usual = Sealing("warm,cold,adequate", "r6");
        Check.Same(usual, Sealing("warm,cold,adequate", "r6"), "the same Sealing gives the same checksum");
        Check.That(usual != Sealing("warm,adequate,cold", "r6"), "a different allocation changes it");
        Check.That(usual != Sealing("warm,cold,adequate", "r7"), "a different apprentice changes it");
        Check.That(usual != Sealing("warm,cold,adequate", "none"), "an empty apprentice place changes it");
        Check.That(usual != Sealing("warm,cold,adequate", "r6", seed: 6), "a different seed changes it");
    }

    /// <summary>The Part 1 finish line: an automated replay of the same commands matches, after every phase.</summary>
    public static void AReplayOfTheSameCommandsMatches()
    {
        string[] households = { "h1", "h2", "h3", "h4" };
        string[] levels = { "cold", "adequate", "warm", "hot" };
        string[] apprentices = { "none", "r1", "r2", "r3", "r5", "r6", "r7", "r9" };
        for (int seed = 1; seed <= 60; seed++)
        {
            // A scripted player who taps around, mistakes included. The taps come from a small counter of the test's own.
            uint dice = (uint)seed * 2654435761u;
            int Next(int below)
            {
                dice = dice * 1664525u + 1013904223u;
                return (int)((dice >> 8) % (uint)below);
            }

            Simulation sim = Play.Start(seed);
            int accepted = 0;
            for (int tap = 0; tap < 14; tap++)
            {
                CommandResult result = Next(3) == 0
                    ? sim.AssignApprentice(apprentices[Next(apprentices.Length)])
                    : sim.SetHeat(households[Next(households.Length)], levels[Next(levels.Length)]);
                if (result.Accepted) accepted++;
            }
            // Whoever is still not set goes cold, which always fits.
            foreach (HouseholdReadout household in sim.Households().Where(household => household.Level == ""))
            {
                Play.Accepted(sim.SetHeat(household.Id, "cold"), "SetHeat cold");
                accepted++;
            }
            Play.Accepted(sim.SealDoors(), "SealDoors");
            Play.Accepted(sim.ResolveWinter(), "ResolveWinter");

            RunRecord record = sim.RunRecord();
            Check.Same(accepted + 2, record.Commands.Count, $"seed {seed}: the record holds the accepted commands and no rejected one");
            ReplayResult replay = Simulation.Replay(record);
            Check.That(replay.Accepted, $"seed {seed}: the replay is accepted, not refused as {replay.Reason}");
            Check.That(replay.Matches, $"seed {seed}: the replay matches: {replay.Line}");
            Check.Same("The replay matches the original after every phase.", replay.Line, "the line");
            Check.Same("9 sealing,9 winter", string.Join(",", replay.Phases.Select(phase => $"{phase.Year} {phase.Phase}")), "both phases are compared");
            Check.That(replay.Phases.All(phase => phase.Matches && phase.Recorded == phase.Replayed), "each phase's checksums agree");

            // And the long way round: a second simulation fed the record's commands ends up identical in every readout.
            Simulation again = Play.Start(seed);
            foreach (LoggedCommand command in record.Commands)
            {
                CommandResult result = command.Name switch
                {
                    "SetHeat" => again.SetHeat(command.Arguments[0], command.Arguments[1]),
                    "AssignApprentice" => again.AssignApprentice(command.Arguments[0]),
                    "SealDoors" => again.SealDoors(),
                    _ => again.ResolveWinter(),
                };
                Play.Accepted(result, $"seed {seed}: {command.Name} on the second simulation");
            }
            Check.Same(Play.Snapshot(sim), Play.Snapshot(again), $"seed {seed}: the original and the run rebuilt from its record");
        }
    }

    /// <summary>
    /// A command the replay does not know can be played and recorded, but its record can never be replayed. This test
    /// finds the simulation's commands for itself, so a new command fails here until the replay knows it and the
    /// run below uses it.
    /// </summary>
    public static void EveryCommandCanBeReplayed()
    {
        // Every public method that answers with a CommandResult is a command. StartRun is the one a record does not
        // list, because the starting state and the seed already say what it did.
        var commands = typeof(Simulation).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.ReturnType == typeof(CommandResult) && method.Name != nameof(Simulation.StartRun))
            .OrderBy(method => method.Name, StringComparer.Ordinal).ToList();
        Check.That(commands.Count >= 6, "the test found the simulation's commands");

        // Two requests leave one slot for the admission vote.
        Simulation sim = Play.Start(1, "good-winter");
        Play.Winter(sim, "adequate,adequate,adequate", "r6");
        Play.Accepted(sim.MakePromise("r6", "call-vote", "q1"), "promise a hearing");
        Play.Accepted(sim.TableProposal("admission", "q1"), "table admission");
        Play.Accepted(sim.CallVote("q1", "no"), "call the vote");
        Play.Reckon(sim, Play.Promise);
        RunRecord record = sim.RunRecord();
        foreach (MethodInfo command in commands)
        {
            Check.That(record.Commands.Any(logged => logged.Name == command.Name),
                $"{command.Name} is a command, and the run in this test never uses it. Add it to the run, so that its replay is tested.");
        }
        ReplayResult replay = Simulation.Replay(record);
        Check.That(replay.Accepted && replay.Matches, $"the run that uses every command replays and matches: {replay.Line}");

        // And each command alone. Its arguments here mean nothing, so the fresh simulation rejects it, and the record
        // is refused for that reason. A record is refused as unreadable only when the replay does not know the command.
        foreach (MethodInfo command in commands)
        {
            var arguments = Enumerable.Repeat("nothing", command.GetParameters().Length).ToArray();
            var alone = record with { Commands = new[] { new LoggedCommand(command.Name, arguments) }, Checksums = Array.Empty<PhaseChecksum>() };
            ReplayResult result = Simulation.Replay(alone);
            Check.That(!result.Accepted, $"{command.Name} with meaningless arguments is not replayed");
            Check.Same("record-command-rejected", result.Reason, $"the replay knows {command.Name}, so it runs it and reports what the simulation said");
        }
    }

    public static void ARecordCanBeReplayedPartWayThroughARun()
    {
        Simulation sim = Play.Start(8);
        ReplayResult nothing = Simulation.Replay(sim.RunRecord());
        Check.That(nothing.Accepted && nothing.Matches && nothing.Phases.Count == 0, "a record with no finished phase replays, with nothing to compare");
        Check.Same("The record has no finished phase to compare yet.", nothing.Line, "its line");
        Play.Heat(sim, "cold,warm,adequate");
        Play.Accepted(sim.SealDoors(), "SealDoors");
        ReplayResult sealing = Simulation.Replay(sim.RunRecord());
        Check.That(sealing.Matches && sealing.Phases.Count == 1, "after the Sealing there is one phase to compare, and it matches");
    }

    public static void ARecordSurvivesItsTextForm()
    {
        Simulation sim = Play.Start(-17);
        Play.Winter(sim, "warm,cold,adequate", "r7");
        RunRecord record = sim.RunRecord();
        string text = record.ToText();
        Check.That(RunRecord.TryParse(text, out RunRecord back), "the text reads back");
        Check.Same(text, back.ToText(), "and writes out the same again");
        Check.Same(-17, back.Seed, "the seed, minus sign and all");
        Check.Same(record.Commands.Count, back.Commands.Count, "the commands");
        Check.That(Simulation.Replay(text).Matches, "the text form replays and matches");
        Check.That(Simulation.Replay(text.Replace("\n", "\r\n")).Matches, "a copy with Windows line endings replays too");
        Check.That(text.StartsWith("inherit-the-winter-run 1\nscenario bad-winter\nrules " + Rules.Version + "\ndata ", StringComparison.Ordinal), "the text starts with the starting state and the versions");
    }

    public static void AChangedRecordNoLongerMatches()
    {
        Simulation sim = Play.Start(8);
        Play.Winter(sim, "warm,cold,adequate", "r6");
        string text = sim.RunRecord().ToText();

        ReplayResult otherSeed = Simulation.Replay(text.Replace("seed 8\n", "seed 9\n"));
        Check.That(otherSeed.Accepted && !otherSeed.Matches, "another seed replays but does not match");
        Check.Same("The replay differs from the original after year 9, The Sealing.", otherSeed.Line, "the line names the first phase that differs");
        Check.Same("The Sealing,Winter", string.Join(",", otherSeed.Phases.Select(phase => phase.PhaseName)), "each phase has its name");

        ReplayResult otherChoice = Simulation.Replay(text.Replace("AssignApprentice r6", "AssignApprentice r7"));
        Check.That(otherChoice.Accepted && !otherChoice.Matches, "another apprentice replays but does not match");

        ReplayResult shorter = Simulation.Replay(text.Replace("command ResolveWinter\n", ""));
        Check.That(shorter.Accepted && !shorter.Matches, "a record that stops early has a checksum with nothing to match it");
        Check.That(shorter.Phases[0].Matches && !shorter.Phases[1].Matches && shorter.Phases[1].Replayed == "", "the Sealing still matches, and Winter has no replayed checksum");

        ReplayResult impossible = Simulation.Replay(text.Replace("SetHeat h2 cold", "SetHeat h2 warm"));
        Check.That(!impossible.Accepted, "a record whose command is rejected on replay is refused");
        Check.Same("record-command-rejected", impossible.Reason, "the reason");
        Check.Same("Command 2 of the record, SetHeat, was rejected on replay.", impossible.Line, "the line names the command");
    }

    public static void ARecordFromOtherRulesOrOtherDataIsRefused()
    {
        Simulation sim = Play.Start(8);
        Play.Winter(sim, "warm,cold,adequate");
        RunRecord record = sim.RunRecord();

        ReplayResult rules = Simulation.Replay(record with { RulesVersion = "0" });
        Check.That(!rules.Accepted && !rules.Matches, "other rules are refused");
        Check.Same("rules-version-differs", rules.Reason, "the reason");
        Check.Same($"The record was made under rules version 0. This build runs rules version {record.RulesVersion}.", rules.Line, "the line");

        ReplayResult data = Simulation.Replay(record with { DataVersion = "0123456789abcdef" });
        Check.That(!data.Accepted, "other data is refused");
        Check.Same("data-version-differs", data.Reason, "the reason");

        ReplayResult place = Simulation.Replay(record with { Scenario = "nowhere" });
        Check.That(!place.Accepted, "an unknown starting state is refused");
        Check.Same("unknown-scenario", place.Reason, "the reason");
    }

    public static void AnUnreadableRecordIsRefused()
    {
        Simulation sim = Play.Start(8);
        Play.Winter(sim, "warm,cold,adequate");
        string text = sim.RunRecord().ToText();
        string[] broken =
        {
            "", "hello", "inherit-the-winter-run 2\n" + text[(text.IndexOf('\n') + 1)..],
            text.Replace("seed 8", "seed eight"), text.Replace("seed 8\n", ""),
            text.Replace("command SealDoors", "command OpenDoors"), text.Replace("command SealDoors", "command SealDoors now"),
            text.Replace("command SetHeat h1 warm", "command SetHeat h1"), text + "note this line is not part of a record\n",
            text.Replace("checksum 9 winter", "checksum nine winter"),
        };
        foreach (string one in broken)
        {
            ReplayResult result = Simulation.Replay(one);
            Check.That(!result.Accepted, "a broken record is refused: " + one.Replace("\n", " / "));
            Check.Same("unreadable-record", result.Reason, "the reason for: " + one.Replace("\n", " / "));
        }
        Check.Same("This is not a run record this build can read.", Simulation.Replay("hello").Line, "the line");
    }

    /// <summary>
    /// One fixed run of the bad winter, from the Sealing to the end of the Reckoning, kept as a file. The tests
    /// replay it here, and the browser check plays the same commands in the page and compares the page's record with
    /// the same file. That is how the browser build and the tests are shown to agree. When the rules or the data
    /// change on purpose, run the tests once with WRITE_GOLDEN=1.
    /// </summary>
    public static void TheGoldenRunStillGivesItsRecordedChecksums()
    {
        string path = GoldenPath();
        Simulation sim = Play.Start(1);
        Play.Winter(sim, "warm,cold,adequate", "none");
        Play.Reckon(sim, Play.Grant);
        string now = sim.RunRecord().ToText();
        if (Environment.GetEnvironmentVariable("WRITE_GOLDEN") == "1") File.WriteAllText(path, now);

        string golden = File.ReadAllText(path).Replace("\r", "");
        Check.Same(golden, now, "the golden run's record (sim-tests/golden/bad-winter.run)");
        Check.That(golden.Contains("\ncommand AnswerItem a1 grant\ncommand CloseReckoning\n"), "the golden run answers a demand and closes the Reckoning");
        ReplayResult replay = Simulation.Replay(golden);
        Check.That(replay.Accepted && replay.Matches && replay.Phases.Count == 3, "the golden record replays and matches after all three phases");
    }

    private static string GoldenPath([CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here)!, "golden", "bad-winter.run");
}
