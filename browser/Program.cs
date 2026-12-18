using System.Runtime.InteropServices.JavaScript;
using InheritTheWinter.Browser;

/// <summary>
/// What the page can call: exactly the commands and readouts in docs/CONTRACT.md, each answering with JSON text.
/// The work is in Bridge.cs, which the simulation's tests also compile.
/// </summary>
public static partial class Program
{
    private static readonly Bridge bridge = new();

    public static void Main() { }

    [JSExport] public static string StartRun(string scenario, int seed) => bridge.StartRun(scenario, seed);
    [JSExport] public static string SetHeat(string household, string level) => bridge.SetHeat(household, level);
    [JSExport] public static string AssignApprentice(string resident) => bridge.AssignApprentice(resident);
    [JSExport] public static string SealDoors() => bridge.SealDoors();
    [JSExport] public static string ResolveWinter() => bridge.ResolveWinter();
    [JSExport] public static string AnswerItem(string item, string answer) => bridge.AnswerItem(item, answer);
    [JSExport] public static string TableProposal(string kind, string target) => bridge.TableProposal(kind, target);
    [JSExport] public static string MakePromise(string to, string kind, string target) => bridge.MakePromise(to, kind, target);
    [JSExport] public static string CallVote(string request, string keeperChoice) => bridge.CallVote(request, keeperChoice);
    [JSExport] public static string VoteResult() => bridge.VoteResult();
    [JSExport] public static string Leadership() => bridge.Leadership();
    [JSExport] public static string Succession() => bridge.Succession();
    [JSExport] public static string Dials(string resident) => bridge.Dials(resident);
    [JSExport] public static string CloseReckoning() => bridge.CloseReckoning();

    [JSExport] public static string Scenarios() => bridge.Scenarios();
    [JSExport] public static string Run() => bridge.Run();
    [JSExport] public static string Settlement() => bridge.Settlement();
    [JSExport] public static string Households() => bridge.Households();
    [JSExport] public static string Residents() => bridge.Residents();
    [JSExport] public static string Forecast() => bridge.Forecast();
    [JSExport] public static string WinterReport() => bridge.WinterReport();
    [JSExport] public static string Agenda() => bridge.Agenda();
    [JSExport] public static string Ledger() => bridge.Ledger();
    [JSExport] public static string Chronicle() => bridge.Chronicle();
    [JSExport] public static string Why(string resident) => bridge.Why(resident);
    [JSExport] public static string Memories(string resident) => bridge.Memories(resident);
    [JSExport] public static string RunRecord() => bridge.RunRecord();
    [JSExport] public static string Replay(string recordText) => bridge.Replay(recordText);
}
