namespace InheritTheWinter.Sim;

/// <summary>The request and the people who can vote are part of the starting state.</summary>
internal sealed record RequestData(string Id, string Family, string Sponsor, IReadOnlyList<string> Voters,
    IReadOnlyList<TieData> Ties);
internal sealed record TieData(string From, string To, int Affection, int Trust, int Respect);
internal sealed record Ballot(string Resident, int Loyalty, int Trust, int Heat, int Values, int Ambition)
{
    public int Total => Loyalty + Trust + Heat + Values + Ambition;
}
internal sealed record Motion(string Id, int Year, int Slot, string Event, IReadOnlyList<Ballot> Ballots);

public sealed record DialReadout(string Toward, int Affection, int Trust, int Respect);
public sealed record BallotReadout(string Resident, int Loyalty, int Trust, int Heat, int Values, int Ambition,
    int Total, bool Yes, string Line);
public sealed record VoteReadout(string Request, string Sponsor, string Proposal, int Slot, bool Held, bool Passed,
    string Line, string Result, IReadOnlyList<BallotReadout> Ballots);

/// <summary>The Keeper can secure a hearing. Only the residents can decide admission.</summary>
internal static class Admissions
{
    public const string Hearing = "call-vote";
    public const string Kind = "admission";

    public static DialReadout Dials(State state, string from, string to)
    {
        TieData? pair = state.Scenario.Request?.Ties.FirstOrDefault(t => t.From == from && t.To == to);
        return new DialReadout(to, pair?.Affection ?? Rules.NeutralDial, pair?.Trust ?? Rules.NeutralDial, pair?.Respect ?? Rules.NeutralDial);
    }

    public static IReadOnlyList<Ballot> Vote(State state, RequestData request)
    {
        var votes = new List<Ballot>();
        foreach (ResidentState person in state.Residents)
        {
            if (!request.Voters.Contains(person.Id)) continue;
            int loyalty = ((Bonds.Loyalty(state, person) ?? Rules.NeutralDial) - Rules.NeutralDial) / Rules.VoteStep;
            int trust = person.Id == request.Sponsor ? Rules.SponsorSupport : (Dials(state, person.Id, request.Sponsor).Trust - Rules.NeutralDial) / Rules.VoteStep;
            int heat = state.HomeOf(person).Fixed == Heat.Cold ? Rules.ColdVote : 0;
            int values = person.Values.Sum(value => value switch
            {
                "fairness" or "merit" or "freedom" => Rules.WelcomingValue,
                "safety" or "tradition" => Rules.CautiousValue,
                _ => 0
            });
            int ambition = person.Ambition is { Strength: Rules.Strong } ? Rules.CompetingWish : 0;
            votes.Add(new Ballot(person.Id, loyalty, trust, heat, values, ambition));
        }
        return votes;
    }

    public static VoteReadout Read(State state, Templates text, RequestData request)
    {
        Motion? motion = state.Motion;
        var lines = new List<BallotReadout>();
        foreach (Ballot vote in motion?.Ballots ?? Array.Empty<Ballot>())
        {
            string reason = vote.Resident == request.Sponsor ? "vote.sponsor" : "vote.trust";
            string line = text.Line(reason, ("name", state.Resident(vote.Resident)!.Name),
                ("sponsor", state.Resident(request.Sponsor)!.Name), ("choice", text.Fill(vote.Total > 0 ? "vote.yes" : "vote.no")),
                ("loyalty", Signed(vote.Loyalty)), ("trust", Signed(vote.Trust)), ("heat", Signed(vote.Heat)),
                ("values", Signed(vote.Values)), ("ambition", Signed(vote.Ambition)), ("total", Signed(vote.Total)));
            if (vote.Total == 0) line += " " + text.Fill("vote.zero");
            lines.Add(new BallotReadout(vote.Resident, vote.Loyalty, vote.Trust, vote.Heat, vote.Values,
                vote.Ambition, vote.Total, vote.Total > 0, line));
        }
        int yes = lines.Count(v => v.Yes), no = lines.Count - yes;
        string outcome = yes > no ? "passed" : yes == no ? "tied" : "failed";
        string result = lines.Count == 0 ? "" : text.Line("vote." + outcome, ("family", request.Family),
            ("yes", Digits.Of(yes)), ("no", Digits.Of(no)));
        return new VoteReadout(request.Id, request.Sponsor, motion?.Id ?? "", motion?.Slot ?? 0, lines.Count > 0,
            yes > no, text.Line("vote.request", ("family", request.Family), ("sponsor", state.Resident(request.Sponsor)!.Name)), result, lines);
    }

    private static string Signed(int number) => (number > 0 ? "+" : "") + Digits.Of(number);
}
