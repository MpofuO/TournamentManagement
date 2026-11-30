namespace API.Entities;

public class Match
{
    public int MatchId { get; set; }
    public DateTime MatchDate { get; set; }
    public int? HomeTeamScore { get; set; }
    public int? AwayTeamScore { get; set; }

    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; } = null!;
    public int HomeTeamId { get; set; }
    public Team HomeTeam { get; set; } = null!;
    public int AwayTeamId { get; set; }
    public Team AwayTeam { get; set; } = null!;
}
