# Page and Component Descriptions

| Page | Purpose |
|---|---|
| `Default.aspx` | Landing page |
| `Register.aspx` | Create a new user account |
| `Login.aspx` | Sign in |
| `Dashboard.aspx` | User overview after login |
| `Admin.aspx` | Administrator controls |
| `CreateAuction.aspx` | Admin creates a new auction (name, rules, budget) |
| `AuctionLobby.aspx` | List of available auctions |
| `JoinAuction.aspx` | Participant joins an auction |
| `LiveAuction.aspx` | Real-time bidding room |
| `BidValidation.aspx` | Checks a bid against rules and remaining budget |
| `Budget.aspx` | Budget view for a participant or team |
| `Teams.aspx` | Manage teams |
| `Players.aspx` | Manage the players being auctioned |
| `AuctionOutcome.aspx` | Final outcome of a single auction |
| `Results.aspx` | Summary of results |
| `Analytics.aspx` | Charts and statistics |
| `About.aspx`, `Contact.aspx` | Informational pages |

## Shared Components
- `Site.Master`, `MasterPage.master`, `Site.Mobile.Master`: layouts
- `ViewSwitcher.ascx`: desktop/mobile switcher
- `Money.cs`: currency formatting and arithmetic helper
- `Global.asax`: application start-up, bundles and routes
- `Services/`: business logic used by the pages
- `Models/`: data classes

> Review each description against the code and adjust wording where behaviour differs.
