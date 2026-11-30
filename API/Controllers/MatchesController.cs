using API.DTOs;
using API.Extensions;
using API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class MatchesController(IUnitOfWork uow) : BaseController
{
    [HttpGet("{matchId:int}")]
    public async Task<ActionResult<MatchDto>> GetMatch(int matchId)
    {
        var match = await uow.Matches.GetWithTeamsAsync(matchId);
        if (match == null) return NotFound("Match not found");
        return Ok(match.ToDto());
    }

    [HttpPatch("{matchId:int}")]
    public async Task<ActionResult> SetMatchDate(int matchId, [FromBody] DateTime date)
    {
        var match = await uow.Matches.GetByIdAsync(matchId);
        if (match == null) return NotFound("Match not found");

        match.MatchDate = date;
        if (await uow.CompleteAsync()) return NoContent();

        return BadRequest("Failed to update match date");
    }

    [HttpPut("{matchId:int}/result")]
    public async Task<ActionResult> SetMatchResult(int matchId, [FromBody] MatchResultDto result)
    {
        var match = await uow.Matches.GetByIdAsync(matchId);
        if (match == null) return NotFound("Match not found");

        match.HomeTeamScore = result.HomeTeamScore;
        match.AwayTeamScore = result.AwayTeamScore;
        if (await uow.CompleteAsync()) return Ok("Match result updated successfully");

        return BadRequest("Failed to update match result");
    }

    [HttpDelete("{matchId:int}/result")]
    public async Task<ActionResult> DeleteMatchResult(int matchId)
    {
        var match = await uow.Matches.GetByIdAsync(matchId);
        if (match == null) return NotFound("Match not found");

        match.HomeTeamScore = null;
        match.AwayTeamScore = null;
        if (await uow.CompleteAsync()) return Ok("Match result deleted successfully");

        return BadRequest("Failed to delete match result");
    }
}
