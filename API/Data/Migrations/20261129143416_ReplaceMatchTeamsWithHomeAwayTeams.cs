using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceMatchTeamsWithHomeAwayTeams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Tournaments_TournamentId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_TournamentTeams_Teams_TeamID",
                table: "TournamentTeams");

            migrationBuilder.DropForeignKey(
                name: "FK_TournamentTeams_Tournaments_TournamentId",
                table: "TournamentTeams");

            migrationBuilder.DropTable(
                name: "MatchTeams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TournamentTeams",
                table: "TournamentTeams");

            migrationBuilder.DropIndex(
                name: "IX_TournamentTeams_TournamentId",
                table: "TournamentTeams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tournaments",
                table: "Tournaments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Matches",
                table: "Matches");

            migrationBuilder.RenameTable(
                name: "TournamentTeams",
                newName: "TournamentTeam");

            migrationBuilder.RenameTable(
                name: "Tournaments",
                newName: "Tournament");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "Team");

            migrationBuilder.RenameTable(
                name: "Matches",
                newName: "Match");

            migrationBuilder.RenameIndex(
                name: "IX_TournamentTeams_TeamID",
                table: "TournamentTeam",
                newName: "IX_TournamentTeam_TeamID");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_NormalizedTeamName",
                table: "Team",
                newName: "IX_Team_NormalizedTeamName");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_Abbreviation",
                table: "Team",
                newName: "IX_Team_Abbreviation");

            migrationBuilder.RenameIndex(
                name: "IX_Matches_TournamentId",
                table: "Match",
                newName: "IX_Match_TournamentId");

            migrationBuilder.AddColumn<int>(
                name: "AwayTeamId",
                table: "Match",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AwayTeamScore",
                table: "Match",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HomeTeamId",
                table: "Match",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HomeTeamScore",
                table: "Match",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TournamentTeam",
                table: "TournamentTeam",
                column: "TournamentTeamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tournament",
                table: "Tournament",
                column: "TournamentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Team",
                table: "Team",
                column: "TeamID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Match",
                table: "Match",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_TournamentTeam_TournamentId_TeamID",
                table: "TournamentTeam",
                columns: new[] { "TournamentId", "TeamID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Match_AwayTeamId",
                table: "Match",
                column: "AwayTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Match_HomeTeamId",
                table: "Match",
                column: "HomeTeamId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Matches_DifferentTeams",
                table: "Match",
                sql: "[HomeTeamId] <> [AwayTeamId]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Matches_GoalsRange",
                table: "Match",
                sql: "([HomeTeamScore] IS NULL OR [HomeTeamScore] BETWEEN 0 AND 99) AND ([AwayTeamScore] IS NULL OR [AwayTeamScore] BETWEEN 0 AND 99)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Matches_ResultComplete",
                table: "Match",
                sql: "([HomeTeamScore] IS NULL AND [AwayTeamScore] IS NULL) OR ([HomeTeamScore] IS NOT NULL AND [AwayTeamScore] IS NOT NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Team_AwayTeamId",
                table: "Match",
                column: "AwayTeamId",
                principalTable: "Team",
                principalColumn: "TeamID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Team_HomeTeamId",
                table: "Match",
                column: "HomeTeamId",
                principalTable: "Team",
                principalColumn: "TeamID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Tournament_TournamentId",
                table: "Match",
                column: "TournamentId",
                principalTable: "Tournament",
                principalColumn: "TournamentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentTeam_Team_TeamID",
                table: "TournamentTeam",
                column: "TeamID",
                principalTable: "Team",
                principalColumn: "TeamID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentTeam_Tournament_TournamentId",
                table: "TournamentTeam",
                column: "TournamentId",
                principalTable: "Tournament",
                principalColumn: "TournamentId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Match_Team_AwayTeamId",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_Match_Team_HomeTeamId",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_Match_Tournament_TournamentId",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_TournamentTeam_Team_TeamID",
                table: "TournamentTeam");

            migrationBuilder.DropForeignKey(
                name: "FK_TournamentTeam_Tournament_TournamentId",
                table: "TournamentTeam");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TournamentTeam",
                table: "TournamentTeam");

            migrationBuilder.DropIndex(
                name: "IX_TournamentTeam_TournamentId_TeamID",
                table: "TournamentTeam");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tournament",
                table: "Tournament");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Team",
                table: "Team");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Match",
                table: "Match");

            migrationBuilder.DropIndex(
                name: "IX_Match_AwayTeamId",
                table: "Match");

            migrationBuilder.DropIndex(
                name: "IX_Match_HomeTeamId",
                table: "Match");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Matches_DifferentTeams",
                table: "Match");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Matches_GoalsRange",
                table: "Match");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Matches_ResultComplete",
                table: "Match");

            migrationBuilder.DropColumn(
                name: "AwayTeamId",
                table: "Match");

            migrationBuilder.DropColumn(
                name: "AwayTeamScore",
                table: "Match");

            migrationBuilder.DropColumn(
                name: "HomeTeamId",
                table: "Match");

            migrationBuilder.DropColumn(
                name: "HomeTeamScore",
                table: "Match");

            migrationBuilder.RenameTable(
                name: "TournamentTeam",
                newName: "TournamentTeams");

            migrationBuilder.RenameTable(
                name: "Tournament",
                newName: "Tournaments");

            migrationBuilder.RenameTable(
                name: "Team",
                newName: "Teams");

            migrationBuilder.RenameTable(
                name: "Match",
                newName: "Matches");

            migrationBuilder.RenameIndex(
                name: "IX_TournamentTeam_TeamID",
                table: "TournamentTeams",
                newName: "IX_TournamentTeams_TeamID");

            migrationBuilder.RenameIndex(
                name: "IX_Team_NormalizedTeamName",
                table: "Teams",
                newName: "IX_Teams_NormalizedTeamName");

            migrationBuilder.RenameIndex(
                name: "IX_Team_Abbreviation",
                table: "Teams",
                newName: "IX_Teams_Abbreviation");

            migrationBuilder.RenameIndex(
                name: "IX_Match_TournamentId",
                table: "Matches",
                newName: "IX_Matches_TournamentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TournamentTeams",
                table: "TournamentTeams",
                column: "TournamentTeamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tournaments",
                table: "Tournaments",
                column: "TournamentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "TeamID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Matches",
                table: "Matches",
                column: "MatchId");

            migrationBuilder.CreateTable(
                name: "MatchTeams",
                columns: table => new
                {
                    MatchTeamId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatchId = table.Column<int>(type: "int", nullable: false),
                    TeamID = table.Column<int>(type: "int", nullable: false),
                    GoalsScored = table.Column<int>(type: "int", nullable: false),
                    IsWinner = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchTeams", x => x.MatchTeamId);
                    table.ForeignKey(
                        name: "FK_MatchTeams_Matches_MatchId",
                        column: x => x.MatchId,
                        principalTable: "Matches",
                        principalColumn: "MatchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MatchTeams_Teams_TeamID",
                        column: x => x.TeamID,
                        principalTable: "Teams",
                        principalColumn: "TeamID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TournamentTeams_TournamentId",
                table: "TournamentTeams",
                column: "TournamentId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchTeams_MatchId",
                table: "MatchTeams",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchTeams_TeamID",
                table: "MatchTeams",
                column: "TeamID");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Tournaments_TournamentId",
                table: "Matches",
                column: "TournamentId",
                principalTable: "Tournaments",
                principalColumn: "TournamentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentTeams_Teams_TeamID",
                table: "TournamentTeams",
                column: "TeamID",
                principalTable: "Teams",
                principalColumn: "TeamID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TournamentTeams_Tournaments_TournamentId",
                table: "TournamentTeams",
                column: "TournamentId",
                principalTable: "Tournaments",
                principalColumn: "TournamentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
