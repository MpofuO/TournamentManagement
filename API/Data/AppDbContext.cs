using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tournament> Tournaments { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<TournamentTeam> TournamentTeams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tournament>(e =>
        {
            e.ToTable("Tournament");

            e.HasMany(t => t.TournamentTeams)
            .WithOne(tt => tt.Tournament)
            .HasForeignKey(tt => tt.TournamentId);

            e.HasMany(t => t.Matches)
            .WithOne(m => m.Tournament)
            .HasForeignKey(m => m.TournamentId);
        });


        modelBuilder.Entity<Team>(e =>
        {
            e.ToTable("Team");

            e.Property(t => t.TeamName).HasMaxLength(40).IsRequired();
            e.Property(t => t.NormalizedTeamName).HasMaxLength(40).IsRequired();
            e.HasIndex(t => t.NormalizedTeamName).IsUnique();
            e.HasIndex(t => t.Abbreviation).IsUnique();

            e.HasMany(t => t.TournamentTeams)
            .WithOne(tt => tt.Team)
            .HasForeignKey(tt => tt.TeamID);

            e.HasMany(t => t.HomeMatches)
            .WithOne(m => m.HomeTeam)
            .HasForeignKey(m => m.HomeTeamId)
            .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(t => t.AwayMatches)
            .WithOne(m => m.AwayTeam)
            .HasForeignKey(m => m.AwayTeamId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Match>(e =>
        {
            e.ToTable("Match");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Matches_DifferentTeams", "[HomeTeamId] <> [AwayTeamId]");
                t.HasCheckConstraint("CK_Matches_GoalsRange",
                    "([HomeTeamScore] IS NULL OR [HomeTeamScore] BETWEEN 0 AND 99) AND ([AwayTeamScore] IS NULL OR [AwayTeamScore] BETWEEN 0 AND 99)");
                t.HasCheckConstraint("CK_Matches_ResultComplete",
                    "([HomeTeamScore] IS NULL AND [AwayTeamScore] IS NULL) OR ([HomeTeamScore] IS NOT NULL AND [AwayTeamScore] IS NOT NULL)");
            });
        });

        modelBuilder.Entity<TournamentTeam>(e =>
        {
            e.ToTable("TournamentTeam");

            e.HasIndex(tt => new { tt.TournamentId, tt.TeamID }).IsUnique();
        });

    }

}
