using API.DTOs;
using API.Entities;

namespace API.Extensions;

public static class DTOExtensions
{
    public static Team ToEntity(this TeamDto dto)
    {
        return new Team
        {
            TeamName = dto.TeamName,
            Abbreviation = dto.Abbreviation
        };
    }

    public static TeamDto ToDto(this Team entity)
    {
        return new TeamDto
        {
            TeamId = entity.TeamID,
            TeamName = entity.TeamName,
            Abbreviation = entity.Abbreviation
        };
    }

    public static MatchDto ToDto(this Match entity)
    {
        return new MatchDto
        {
            MatchId = entity.MatchId,
            MatchDate = entity.MatchDate,
            HomeTeamName = entity.HomeTeam.TeamName,
            HomeTeamScore = entity.HomeTeamScore,
            AwayTeamName = entity.AwayTeam.TeamName,
            AwayTeamScore = entity.AwayTeamScore
        };
    }
}
