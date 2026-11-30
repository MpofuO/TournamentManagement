namespace API.DTOs;

public class MatchDto
{
    public int MatchId { get; set; }
    public DateTime MatchDate { get; set; }
    public int? HomeTeamScore { get; set; }
    public int? AwayTeamScore { get; set; }
    public string? HomeTeamName { get; set; }
    public string? AwayTeamName { get; set; }
}
