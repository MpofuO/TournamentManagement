using API.Entities;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class MatchRepository : BaseRepository<Match>, IMatchRepository
{
    public MatchRepository(AppDbContext context) : base(context) { }

    public Task<Match?> GetByDateAsync(int tournamentId, DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);

        return context.Matches.FirstOrDefaultAsync(m =>
            m.TournamentId == tournamentId &&
            m.MatchDate >= start && m.MatchDate < end);
    }

    public async Task<IEnumerable<Match>> GetByTournamentAsync(int tournamentId)
    {
        return await context.Matches.Where(m => m.TournamentId == tournamentId).ToListAsync();
    }

    public Task<Match?> GetWithTeamsAsync(int matchId)
    {
        return context.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .FirstOrDefaultAsync(m => m.MatchId == matchId);
    }
}
