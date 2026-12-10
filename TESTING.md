# SkillPledge manual testing guide

## How to test

Run these commands from the repository root in PowerShell. The `http` and `https` launch profiles both set the app environment to Development; use `https` when checking project link sharing.

```powershell
dotnet user-secrets set "DemoUsers:Password" "<choose-a-password>" --project .\SkillPledge4\SkillPledge4.csproj
dotnet run --project .\SkillPledge4\SkillPledge4.csproj --launch-profile https
```

The `http` and `https` launch profiles set `ASPNETCORE_ENVIRONMENT` to `Development`. In Development, startup applies EF Core migrations and seeds demo data. The demo accounts share the password value stored in the `DemoUsers:Password` user secret:

| Demo account | Password |
|---|---|
| `avery.vale@skillpledge.test` | The value you set for `DemoUsers:Password` |
| `milo.fern@skillpledge.test` | The value you set for `DemoUsers:Password` |
| `nia.sol@skillpledge.test` | The value you set for `DemoUsers:Password` |
| `orin.wren@skillpledge.test` | The value you set for `DemoUsers:Password` |

No demo password is hard-coded in the repository. Keep the password in user secrets, not in a source file. The seeder does not replace an existing demo account's password. To reset all local demo data, stop the app, confirm that the configured connection points to your development database, and drop that database:

```powershell
dotnet ef database drop --force --project .\SkillPledge4\SkillPledge4.csproj
dotnet run --project .\SkillPledge4\SkillPledge4.csproj --launch-profile https
```

The current `appsettings.json` points to LocalDB database `aspnet-SkillPledge4-3ca2bfc2-6d0d-4113-960f-1dadecc25e22`. On a machine using a different connection string, verify the configured target before running the destructive drop command. On restart in Development, the app reapplies migrations and creates the demo accounts, skills, projects, and pledges.

## US1 — Sign in

The repository history identifies US1 as login work. The exact acceptance-criteria text is not present in the repository.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T01 | Open **Log in**, enter `avery.vale@skillpledge.test` and the configured demo password, then submit. | The account signs in and the navigation shows the signed-in account menu. |  |  |
| T02 | Sign out, then try to sign in with a demo email and an incorrect password. | Sign-in is rejected and an error is shown; the account remains signed out. |  |  |
| T03 | While signed out, open `/Projects/Create`. | The protected page requires sign-in and displays the Identity login page. |  |  |

## US2 — Create a project

The repository history identifies US2 as project creation. Creation is available to signed-in users at **Post a project** (`/Projects/Create`).

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T04 | Sign in as Avery. Open **Post a project**. Enter a title, description, future deadline, and at least one skill; submit. | The project is created as Open and its details page displays the submitted information and selected skills. |  |  |
| T05 | On **Post a project**, leave the title and description blank and submit. | Required-field validation is shown and no project is created. |  |  |
| T06 | Submit a project with today's date or a past deadline. | Deadline validation says it must be in the future; no project is created. |  |  |
| T07 | Submit a project without selecting any skill. | Skill validation asks for at least one skill; no project is created. |  |  |

## US3 — Browse projects and view details

The repository history identifies US3 as project browsing. Project pages use `/Projects` and `/Projects/Details/{id}`.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T08 | Open **Projects** and select an open seeded project. | The open-project list shows project cards; the details page shows its status, deadline, needed skills, skill coverage, and pledges. |  |  |
| T09 | As a project owner, change a project to **In progress** or **Completed**. Return to **Projects**. | The project is no longer in the open-project list. Its details remain viewable by URL and it has no offer action. |  |  |
| T10 | Open `/Projects/Details/2147483647`. | The request returns Not Found for the unknown project ID. |  |  |

## US4 — Edit and delete a project

The repository history identifies US4 project-editing and project-deletion work. Only the project owner may edit or delete it.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T11 | Sign in as the owner, open the project's details, choose **Edit**, change its description or status, and save. | The details page shows the saved change. |  |  |
| T12 | As the owner, edit a project and submit with no skills selected or with a changed deadline in the past. | Validation is shown and the project is not updated. |  |  |
| T13 | Sign in as the other demo account and open `/Projects/Edit/{project-id}` for a project it does not own. | Access is denied (a forbidden response or the Identity access-denied page); the project is unchanged. |  |  |
| T14 | As the owner, open `/Projects/Edit/2147483647`. | The request returns Not Found. |  |  |
| T15 | As the owner, open **Delete** for a project, then choose **Cancel**. | The details page opens and the project remains in the list. |  |  |
| T16 | As the owner, open **Delete** and choose **Delete**. | The project is deleted and is absent from the open-project list. |  |  |
| T17 | Sign in as the other demo account and open `/Projects/Delete/{project-id}` for a project it does not own. | Access is denied and the project remains unchanged. |  |  |

## US7 — Search, filter, and sort projects

The repository history identifies US7 as project search and sorting. These controls are on `/Projects`.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T18 | Search for a word in a seeded project's title or description, then select **Filter**. | Matching open projects are shown. |  |  |
| T19 | Choose a skill and **Nearest deadline**, then apply the filters. Repeat with **Most popular**. | Results match the selected skill; the first sort orders by deadline and the second by pledge count. |  |  |
| T20 | Search for a phrase that is not present in any project and apply the filter. | The page displays **No projects found**. |  |  |
| T21 | Set `skillId` to a number that is not a seeded skill ID in the `/Projects` query string. | No projects match and the page displays **No projects found**. |  |  |
| T22 | Open `/Projects?sort=not-a-sort`. | The unsupported sort value falls back to **Newest**. |  |  |

## US8 — Personal dashboard

The dashboard uses the signed-in user's existing profile page. Complete pledge statuses are visible only on that user's own profile; public profiles retain accepted contributions only.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T37 | Sign in as a user with seeded pledges, open a project with one of your pledges, and select your name to open your profile. | The profile lists your owned projects with project statuses and all pledges you made with each pledge's project, skill, hours, and status. |  |  |
| T38 | As a project owner, accept or decline one of that user's pending pledges. Sign back in as the pledger and reopen your profile. | The pledge's displayed status reflects the owner's decision. |  |  |
| T39 | While signed in as a different user, open a public profile from a pledge link. | The profile shows its existing public information and accepted contributions, but no private **My pledges** list or pending/declined pledge statuses. |  |  |

## Pledges — Offer and withdraw a skill

Pledge creation and withdrawal are implemented in code, but no repository backlog item assigns them a US number. Use an open project owned by the other demo account.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T23 | Sign in as a non-owner, open an open project, choose **Offer**, select a skill the project needs, enter 1–200 hours, and submit. | The project details page shows the new pledge with its skill, hours, and message. |  |  |
| T24 | Submit a pledge with 0 hours, then try again with 201 hours. | Each submission is rejected with the 1–200 hour validation; no pledge is added. |  |  |
| T25 | As the same user, submit another pledge for the same skill and project. | The duplicate is rejected with **You already offer this skill to this project**. |  |  |
| T26 | As the project owner, open `/Pledges/Create?projectId={your-project-id}`. | The form reports **You cannot pledge to your own project** and does not create a pledge. |  |  |
| T27 | As the owner, change a project status to **Completed**. Sign in as another user and attempt to offer a skill to it. | The pledge is rejected because the project is not open for pledges. |  |  |
| T28 | As a pledger, choose **Withdraw** on your own pledge and confirm the browser prompt. | The page returns to project details and the pledge is removed. |  |  |
| T29 | While signed in as a different user, submit the Withdraw form for another user's pledge ID (use browser developer tools to replay the form request). | Access is denied and the pledge remains. |  |  |
| T30 | Submit the Withdraw form with an unknown pledge ID. | The request returns Not Found. |  |  |

## Home page — Top helpers

The home page calculates and displays up to five users with pledges, ordered by total pledged hours. No repository backlog item assigns this behavior a US number.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T31 | After a clean database reset and app startup, open the home page. | **Top helpers** lists Nia before Orin (11 accepted hours across two projects before 10 hours across one project) and shows each helper's project count. |  |  |
| T32 | Sign in as each demo account with seeded pledges and withdraw that account's own seeded pledges. Return to the home page. | The empty state says **No pledges yet** and offers a **Browse projects** link. |  |  |
| T33 | Register a new account without making a pledge, then open the home page. | The account is not listed among top helpers. |  |  |

## Project details — Share a link

Project details include clipboard-copy behavior and a Web Share button when the browser supports it. No repository backlog item assigns this behavior a US number.

| ID | Steps | Expected result | Result | Issue |
|---|---|---|---|---|
| T34 | On an HTTPS project details page, choose **Copy link**. | The project URL is copied and the button briefly says **Link copied**. |  |  |
| T35 | Block clipboard access for the local site, then choose **Copy link**. | A read-only project URL field appears, receives focus, and its text is selected. |  |  |
| T36 | Open project details in a browser that does not support `navigator.share`. | The **Share** button is hidden; **Copy link** remains available. |  |  |

## Gaps—not tests

- The tracked repository contains no US1–US8 backlog document or full acceptance-criteria text. Commit history identifies US1, US2, US3, US4, and US7 labels, but not their full criteria.
- US8 is covered here according to the agreed scope: the signed-in user can see owned projects and all their pledges with statuses on their own profile. The original story mapping for US5, US6, and the remaining pledge, profile, and sharing behaviors is not documented in the repository.
- No additional executable tests are listed for unspecified or unimplemented behavior; the cases above cover only behavior supported by the current branch's code and UI.
