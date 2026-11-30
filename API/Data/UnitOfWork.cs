using API.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly ILogger<UnitOfWork> _logger;

    public UnitOfWork(AppDbContext context, ILogger<UnitOfWork> logger)
    {
        _context = context;
        _logger = logger;
        Tournaments = new TournamentRepository(context);
        Teams = new TeamRepository(context);
        TournamentTeams = new TournamentTeamRepository(context);
        Matches = new MatchRepository(context);
    }

    public ITournamentRepository Tournaments { get; }
    public ITeamRepository Teams { get; }
    public ITournamentTeamRepository TournamentTeams { get; }
    public IMatchRepository Matches { get; }

    public async Task<SaveResult> CompleteAsync()
    {
        if (!_context.ChangeTracker.HasChanges())
            return new SaveResult(true);

        try
        {
            return new SaveResult(await _context.SaveChangesAsync() > 0);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "SaveChanges failed");
            return new SaveResult(false, ex);
        }
    }

}

public readonly record struct SaveResult(bool Succeeded, DbUpdateException? Error = null)
{
    public bool IsDuplicate =>
        Error?.GetBaseException() is SqlException { Number: 2601 or 2627 };
}
