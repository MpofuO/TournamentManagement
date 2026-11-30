# Football Tournament Manager

A tool for one organiser to manage football (soccer) teams and tournaments, schedule matches, record results, and view standings.

> **Status: work in progress.** The current repository contains an ASP.NET Core API with team and match endpoints. Tournament workflows, standings, and the client are not implemented yet.

## Demo

TODO: Add a screenshot or demo link when the client is available.

## Features

### Implemented so far

- List teams and retrieve teams associated with a tournament.
- Create, update, and delete teams.
- Preview and create teams in bulk using `Team Name-ABC` entries.
- Reject duplicate team names and abbreviations. Team-name comparison ignores case and repeated or surrounding spaces.
- Retrieve a match, set its date, enter or update its result, and remove its result.
- Validate team names (1–40 characters), three-letter abbreviations, and scores (0–99).
- Persist data in SQL Server through Entity Framework Core migrations.

### Not implemented yet

- Creating and managing tournaments through the API.
- Selecting tournament teams and generating round-robin fixtures.
- Enforcing the one-match-per-team-per-day rule across tournaments.
- Standings, withdrawals, and automatic tournament completion.
- An organiser-facing web client and the example tournament.

These features are part of the planned first version described in [REQUIREMENTS.md](./REQUIREMENTS.md); they should not be considered available yet.

## Project structure

| Part | Description | Status |
| --- | --- | --- |
| `API/Controllers` | ASP.NET Core API endpoints for teams and matches | In progress |
| `API/DTOs` | Request and response data-transfer objects | In progress |
| `API/Entities` | Entity Framework Core domain entities | In progress |
| `API/Data` | Database context, repositories, unit of work, and migrations | In progress |
| Client | Organiser's web interface | Planned |

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server

### Run the API

1. Configure the `DefaultConnection` connection string for the API using local configuration. Do not commit credentials.
2. From the repository root, run:

   ```powershell
   dotnet run --project API
   ```

   On startup, the API applies any pending Entity Framework Core migrations.

## API testing

The repository includes a Postman collection and local environment in `API/`. Import `TournamentManagement.postman_collection.json` and `TournamentManagement.postman_environment.json` into Postman, then set the environment's `url` variable to the base address reported by the running API.

## Key design decisions and trade-offs

- The backend is an ASP.NET Core Web API targeting .NET 10, with Entity Framework Core and SQL Server.
- Team names are normalized for case- and whitespace-insensitive uniqueness; abbreviations are also required to be unique.
- Match scores are stored together and constrained to the range 0–99.
- The application is scoped to one organiser, as specified in the requirements; login and multiple-organiser support are out of scope.

## What I learned

A learning log covering the project and its .NET concepts will be added when the project is complete: [LEARNINGS.md](./LEARNINGS.md).

## AI assistance

AI tools were used as a reviewer and tutor while building this project: to review code, to explain .NET concepts and conventions, and to compare alternative approaches and tools when the developer wanted to understand the reasons behind a choice. The requirements document, the initial list of API endpoints and the Postman collection were also drafted with AI help. The developer is building the project and makes the design and implementation decisions. A `LEARNINGS.md` documenting what was learned will be added when the project is complete.

## Possible future work

After the first version, possible additions include kick-off times, suggested match calendars, head-to-head tie-breaking, other tournament formats, a read-only spectator view, spreadsheet imports, and a season picker. These are not part of the current implementation.
