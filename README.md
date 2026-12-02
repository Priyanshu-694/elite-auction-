# Elite Auctions

An ASP.NET Web Forms application for running live team-based auctions. Administrators create auctions, participants register and join, bids are validated in real time, and results and analytics are shown once the auction closes.

## Features
- User registration and login
- Admin area for creating and managing auctions
- Auction lobby, join flow and live bidding room
- Bid validation and budget tracking
- Teams and players management
- Auction outcome, results and analytics pages
- Responsive layout with desktop and mobile master pages

## Tech Stack
- ASP.NET Web Forms (.NET Framework), C#
- SQL Server (scripts in `/Database`)
- Bootstrap / CSS in `/Content`, JavaScript in `/Scripts`

## Project Structure
| Folder / File | Purpose |
|---|---|
| `App_Start/` | Bundle and route configuration |
| `Database/` | SQL scripts for schema and seed data |
| `Models/` | Data models |
| `Services/` | Business and data-access logic |
| `Content/`, `Scripts/` | Styles and client scripts |
| `*.aspx` | Pages (see [docs/PAGES.md](docs/PAGES.md)) |
| `Money.cs` | Currency helper |
| `Web.config` | Application configuration |

## Getting Started
1. Clone the repo: `git clone https://github.com/princetoomuch1/elite-auction-.git`
2. Open `EliteAuctions.sln` in Visual Studio.
3. Restore NuGet packages (`packages.config`).
4. Run the scripts in `/Database` against your SQL Server instance.
5. Update the connection string in `Web.config` (do not commit real credentials, see [SECURITY.md](SECURITY.md)).
6. Press **F5** to run with IIS Express.

## Documentation
- [Page descriptions](docs/PAGES.md)
- [Test plan](docs/TEST_PLAN.md)
- [Security patch notes](docs/SECURITY_PATCH.md)
- [Security policy](SECURITY.md)

## Contributing
Fork the repo, create a feature branch, make your change with tests, and open a pull request.

## License
Add a license of your choice (e.g. MIT) before sharing publicly.
