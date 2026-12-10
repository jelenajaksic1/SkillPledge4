# SkillPledge

## 1. Idea

SkillPledge is a student-powered crowdfunding app where people back project ideas with skills and time instead of money. Our goal is to help students find collaborators, share what they know, and turn campus ideas into real projects.

## 2. Features

The features below describe the current code, not mockups. No prototype or wireframe files were found in the repository. The test guide identifies US1–US4, US7, and the agreed US8 dashboard scope; the repository does not document the original story mapping for pledges or profiles.

- **US1 — Account access:** Register, log in, and log out with ASP.NET Core Identity. Email confirmation is not required.
- **US2 — Create projects:** Signed-in students can post projects with a description, deadline, and required skills.
- **US3 — Browse projects:** Browse open projects, view project details, needed skills, pledge coverage, and project status.
- **US4 — Manage projects:** Project owners can edit, change the status of, and delete their projects.
- **US5 — Story mapping unverified:** The app supports offering a needed skill and hours to an open project; owners can accept or decline offers, and pledgers can withdraw them.
- **US6 — Story mapping unverified:** Public student profiles show accepted contributions, skills, hours, backed projects, and owned projects.
- **US7 — Search and filter:** Search open projects, filter by skill, and sort by newest, nearest deadline, or popularity.
- **US8 — Personal dashboard:** On their own profile, signed-in students can see their owned projects and all pledges they made with each pledge's status. Public profiles continue to show accepted contributions.

## 3. Screens

| Page | URL |
|---|---|
| Home | `/` |
| Browse and filter projects | `/Projects` |
| Project details | `/Projects/Details/{id}` |
| Create a project | `/Projects/Create` |
| Edit a project | `/Projects/Edit/{id}` |
| Delete a project | `/Projects/Delete/{id}` |
| Offer a pledge | `/Pledges/Create?projectId={id}` |
| Student profile | `/Profiles/Index/{userId}` |
| Register | `/Identity/Account/Register` |
| Log in | `/Identity/Account/Login` |

## 4. Tech stack

- ASP.NET Core MVC, .NET 10, C#, and Razor
- Bootstrap 5
- Entity Framework Core and SQL Server
- ASP.NET Core Identity
- Windows development uses SQL Server LocalDB; macOS development uses SQL Server in Docker

## 5. How to run

### Windows — LocalDB and Visual Studio

1. Open `SkillPledge4.slnx` in Visual Studio and set `SkillPledge4` as the startup project.
2. From the repository root, set a local demo password:

   ```powershell
   dotnet user-secrets set "DemoUsers:Password" "[PASSWORD]" --project .\SkillPledge4\SkillPledge4.csproj
   ```

3. Press **F5** using a Development launch profile. On startup, the app applies migrations and seeds demo data.

### macOS — SQL Server in Docker and .NET user secrets

1. Start a SQL Server Docker container and make it reachable from the Mac. This repository does not include a Dockerfile or Compose configuration.
2. From the repository root, store the SQL Server connection string and demo password in user secrets. Replace the connection-string placeholder with your local value; do not commit it.

   ```sh
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "[SQL_SERVER_CONNECTION_STRING]" --project ./SkillPledge4/SkillPledge4.csproj
   dotnet user-secrets set "DemoUsers:Password" "[PASSWORD]" --project ./SkillPledge4/SkillPledge4.csproj
   ASPNETCORE_ENVIRONMENT=Development dotnet run --project ./SkillPledge4/SkillPledge4.csproj
   ```

The Development seeder creates these fictional demo accounts. Use the value stored as `DemoUsers:Password` for each account:

- `avery.vale@skillpledge.test`
- `milo.fern@skillpledge.test`
- `nia.sol@skillpledge.test`
- `orin.wren@skillpledge.test`

The addresses above match the current seed data in `Data/DbSeeder.cs`; [`TESTING.md`](TESTING.md) uses these accounts for manual checks.

## 6. Testing

See the [manual testing guide](TESTING.md) for browser-based checks of authentication, projects, pledges, profiles, and sharing.

## 7. Where we used AI

- AI assisted with code implementation, troubleshooting, and documentation drafts.
- Every change was reviewed by a team member.

## 8. What we would build next

These are proposed future ideas; the original “Won't have” list was not available in the repository.

1. Notifications when a project receives a pledge or its status changes.
2. Project workspaces with milestones and progress updates.
3. Skill-based project recommendations for students.
