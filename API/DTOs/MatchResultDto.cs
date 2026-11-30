using System.ComponentModel.DataAnnotations;

namespace API.DTOs;

public class MatchResultDto
{
    [Required, Range(0, 99, ErrorMessage = "Home team score must be between 0 and 99.")]
    public required int HomeTeamScore { get; set; }

    [Required, Range(0, 99, ErrorMessage = "Away team score must be between 0 and 99.")]
    public required int AwayTeamScore { get; set; }
}
