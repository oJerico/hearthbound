using System.Globalization;
using System.Text;

namespace InheritTheWinter.Sim;

/// <summary>
/// Everything needed to replay a run exactly: the starting state, the rules and data versions, the seed and the
/// accepted commands in order, with the checksum taken after each finished phase (docs/CONTRACT.md, "Replay record").
/// </summary>
public sealed record RunRecord(
    string Scenario, string RulesVersion, string DataVersion, int Seed,
    IReadOnlyList<LoggedCommand> Commands, IReadOnlyList<PhaseChecksum> Checksums)
{
    private const string Header = "inherit-the-winter-run 1";

    /// <summary>The record as plain text, one fact to a line, which <see cref="TryParse"/> reads back.</summary>
    public string ToText()
    {
        var text = new StringBuilder();
        text.Append(Header).Append('\n');
        text.Append("scenario ").Append(Scenario).Append('\n');
        text.Append("rules ").Append(RulesVersion).Append('\n');
        text.Append("data ").Append(DataVersion).Append('\n');
        text.Append("seed ").Append(Digits.Of(Seed)).Append('\n');
        foreach (LoggedCommand command in Commands)
        {
            text.Append("command ").Append(command.Name);
            foreach (string argument in command.Arguments) text.Append(' ').Append(argument);
            text.Append('\n');
        }
        foreach (PhaseChecksum one in Checksums)
        {
            text.Append("checksum ").Append(Digits.Of(one.Year)).Append(' ').Append(one.Phase).Append(' ').Append(one.Checksum).Append('\n');
        }
        return text.ToString();
    }

    /// <summary>Reads the text form back. Anything it does not recognise makes the whole record unreadable.</summary>
    public static bool TryParse(string? text, out RunRecord record)
    {
        record = new RunRecord("", "", "", 0, Array.Empty<LoggedCommand>(), Array.Empty<PhaseChecksum>());
        if (text is null) return false;
        string[] lines = text.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length < 5 || lines[0] != Header) return false;

        string[] head = new string[4];
        string[] labels = { "scenario", "rules", "data", "seed" };
        for (int at = 0; at < 4; at++)
        {
            string[] words = lines[at + 1].Split(' ');
            if (words.Length != 2 || words[0] != labels[at] || words[1] == "") return false;
            head[at] = words[1];
        }
        if (!int.TryParse(head[3], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int seed)) return false;

        var commands = new List<LoggedCommand>();
        var checksums = new List<PhaseChecksum>();
        for (int at = 5; at < lines.Length; at++)
        {
            string[] words = lines[at].Split(' ');
            if (Array.IndexOf(words, "") >= 0) return false;
            if (words[0] == "command" && words.Length >= 2 && checksums.Count == 0)
            {
                commands.Add(new LoggedCommand(words[1], words[2..]));
            }
            else if (words[0] == "checksum" && words.Length == 4
                && int.TryParse(words[1], NumberStyles.None, CultureInfo.InvariantCulture, out int year))
            {
                checksums.Add(new PhaseChecksum(year, words[2], words[3]));
            }
            else
            {
                return false;
            }
        }
        record = new RunRecord(head[0], head[1], head[2], seed, commands, checksums);
        return true;
    }
}
