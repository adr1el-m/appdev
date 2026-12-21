# GuroUP staffroom

GuroUP helps teachers improve their practice and grow as educators through shared resources, classroom conversations, and peer support.

A local ASP.NET Core 10 application for educator resources and classroom discussions. Razor Pages, vanilla JavaScript, ASP.NET Core Identity, Entity Framework Core, and SQLite power the workspace. The editorial staffroom interface and supplied Philippine regional atlas remain intact.

## Implemented workflows

| # | Feature | Behavior |
|---|---|---|
| 1 | Educator accounts | Register, sign in/out, own profile, hashed passwords, separate Teacher/Admin roles, lockout and CSRF protection. |
| 2 | Document contributions | Upload PDF, DOCX or UTF-8 TXT; metadata and authenticated downloads; PDF/TXT browser preview. DOCX downloads for an external document viewer. |
| 3 | Draft → preview → publish | Private working drafts with publication validation. Published revisions remain visible while replacements are prepared privately. |
| 4 | My contributions | Edit, replace attachments, preview, publish, archive and restore. Revision checks prevent stale writes from silently overwriting changes. |
| 5 | Persistence and recovery | EF migrations, SQLite relationships/transactions, one-time JSON migration, online database-and-file ZIP backups. |
| 6 | Resource discovery | Combined text, subject, region, type, grade, language, file-format and classroom-requirement filters. |
| 7 | Resource conversations | Start a discussion from a resource; the question links back to its publication. |
| 8 | Account collections | Create/rename collections, save/remove resources, recover unavailable entries after restoration, and import previous device bookmarks explicitly. |
| 9 | Discussion tools | Search, tags, own-post/reply editing, follow/unfollow, and helpful answers chosen by the question author. |
| 10 | Moderation | Report topics/replies, review full content and reasons, dismiss/hide, explain decisions, restore content, retain an action history. |
| 11 | In-app notifications | Replies, questions to resource authors, helpful answers, saved-resource updates, report decisions and restoration; account-scoped read state. |
| 12 | Permanent URLs | `/resources/{id}`, `/discussions/{id}`, `/educators/{id}` load directly, reload and support browser history. Draft access remains private. |

## Run locally

Use the .NET 10 SDK with the ASP.NET Core 10.0.16 runtime or a newer 10.0 patch. The shared demo teacher account is public. Use sample material only. Port 5191 keeps this development instance separate from the presentation host.

```sh
dotnet restore
dotnet run --urls http://127.0.0.1:5191
```

Open [the GuroUP landing page](http://127.0.0.1:5191/) or go directly to [the staffroom](http://127.0.0.1:5191/staffroom). Create an educator account from **Sign in → Create account**. Accounts created through the UI always receive the Teacher role.

On the first initialization, an administrator is created and its random initial password is saved to the private, ignored `App_Data/bootstrap-admin.txt` file. Sign in through the normal account dialog. The former `demo-admin` passcode endpoint has been removed. To choose initial credentials, supply `STARLINK_BOOTSTRAP_ADMIN_EMAIL` and `STARLINK_BOOTSTRAP_ADMIN_PASSWORD` **before the first startup**. These variables do not reset an existing account.

`STARLINK_DATA_DIR` selects another data directory. The default is `App_Data` in the project root. Keep it private and out of static hosting/Git.

## Data and migration

- `App_Data/starlink.db`: Identity accounts and workspace data. SQLite WAL files may accompany a running database.
- `App_Data/files/`: generated storage names for uploaded attachments, served only through authenticated resource endpoints.
- `App_Data/backups/`: automatic legacy JSON backup and requested workspace ZIPs.
- Existing `platform.json` is backed up and imported once using an import sentinel. The original JSON remains untouched. Imported legacy profiles/resources are labeled demonstration records and have no signed-in owner; new accounts cannot impersonate them.
- `Data/Migrations/` contains schema migrations. Apply through normal startup or `dotnet tool restore` followed by `dotnet ef database update`.
- The supplied atlas retains its 17 legacy boundaries; these are not a claim of current administrative coverage.

## Backup and restore

As an administrator, open **Platform insights → Download workspace backup**. The ZIP contains a consistent SQLite snapshot, attachment files and `RESTORE.txt`. It includes account password hashes and private account records, so store it privately.

1. Stop the application being restored.
2. Extract the ZIP into a new empty data directory. Preserve existing data and separate administrator credentials.
3. Start the same application version with `STARLINK_DATA_DIR` pointing at that directory.
4. Confirm sign-in, resource files, collections, conversations and moderation history before replacing an old installation.

## Verification

Run the API suite only against a disposable local data directory. It creates test accounts, resources, files, collections, discussions and moderation actions.

```sh
dotnet build
STARLINK_DATA_DIR=/tmp/starlink-workspace-check STARLINK_BOOTSTRAP_ADMIN_PASSWORD='IntegrationOnly!42-Teacher' dotnet run --no-build --urls http://127.0.0.1:5190
```

In another terminal:

```sh
python3 scripts/verify_workspace.py http://127.0.0.1:5190
```

Use a new empty test directory; the test administrator password above is intentionally limited to that disposable environment. The PDF fixture is in `output/implementation-2026-11-22/classroom-walkthrough.pdf`.

The images in `screenshots/` document the earlier prototype. See the [final presentation](https://papers.adrielmagalona.com/presentations/guroup-final.pdf) and [recording guide](docs/Video-Script.md) for the current demonstration.

## Operating scope

The public URL https://guroup.adrielmagalona.com uses a Vercel proxy and a temporary Cloudflare tunnel to this Mac. Keep the Mac logged in, awake and online. Use http://127.0.0.1:5189 for the running demo on the host Mac. Dedicated account pages are /login and /register.

The user LaunchAgents com.adrielmagalona.guroup.{app,tunnel,refresh} run the published release, cloudflared and a 90-second check for a changed tunnel URL. The check verifies the new origin before deploying the proxy to the linked GuroUP project. It requires a working Vercel CLI login. Logs, proxy configuration and installed copies of the two proxy scripts are in ~/Library/Application Support/GuroUP. The live SQLite database and uploads live in its data directory, copied from App_Data on December 19, 2026. Back up that live directory before maintenance. Repository builds use separate data. The presentation host uses a self-contained macOS arm64 build. From a clean checkout, run `dotnet publish -c Release -r osx-arm64 --self-contained true -p:RuntimeFrameworkVersion=10.0.16 -o ../guroup-release`. Test that release separately before replacing the site directory and restarting the app agent.

Notifications are in-app. Email verification, password-recovery email delivery, external object storage, malware scanning and dedicated production hosting are not configured. File validation checks supported structure, size and encoding; it is not malware certification. Backups are manual. Configure those services and validate the intended deployment environment before accepting real classroom data.

Sprint plans and prior reports remain historical planning records. This implementation does not backdate completion or change earlier sprint history.
