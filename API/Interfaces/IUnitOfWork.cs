using API.Data;

namespace API.Interfaces;

public interface IUnitOfWork
{
    ITournamentRepository Tournaments { get; }
    ITeamRepository Teams { get; }
    ITournamentTeamRepository TournamentTeams { get; }
    IMatchRepository Matches { get; }
    Task<SaveResult> CompleteAsync();
}
