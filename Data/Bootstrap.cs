using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using System.IO.Compression;

namespace StarLink;
public sealed record WorkspacePaths(string Root)
{
    public string Files => Path.Combine(Root, "files");
    public string Backups => Path.Combine(Root, "backups");
}
public static class Bootstrap
{
    public const string DemoTeacherEmail = "demo@guroup.example";
    public const string DemoTeacherPassword = "GuroUPDemo!2026";

    public static async Task Initialize(IServiceProvider services, string contentRoot, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDb>();
        var paths = scope.ServiceProvider.GetRequiredService<WorkspacePaths>();
        Directory.CreateDirectory(paths.Files); Directory.CreateDirectory(paths.Backups);
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;");
        if (!await db.Imports.AnyAsync(i => i.Id == "legacy-json-v1"))
        {
            var legacy = Path.Combine(paths.Root, "platform.json");
            PlatformData data;
            if (File.Exists(legacy))
            {
                var backup = Path.Combine(paths.Backups, $"legacy-{DateTime.UtcNow:yyyyMMddHHmmss}.json");
                File.Copy(legacy, backup, false);
                data = JsonSerializer.Deserialize<PlatformData>(await File.ReadAllTextAsync(legacy), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new InvalidDataException("Legacy data is invalid; migration stopped.");
            }
            else data = LegacySeed.Seed();
            foreach (var profile in data.Profiles) { profile.IsSample = true; profile.AccountId = null; }
            foreach (var resource in data.Resources) { resource.Status = "Published"; resource.IsSample = true; resource.OwnerId = null; }
            foreach (var topic in data.Topics) foreach (var reply in topic.Replies) reply.TopicId = topic.Id;
            db.Profiles.AddRange(data.Profiles); db.Resources.AddRange(data.Resources); db.Topics.AddRange(data.Topics); db.Imports.Add(new() { Id = "legacy-json-v1" });
            await db.SaveChangesAsync();
        }
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Teacher", "Admin" }) if (!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new(role));
        var users = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();
        if (!(await users.GetUsersInRoleAsync("Admin")).Any())
        {
            var email = Environment.GetEnvironmentVariable("STARLINK_BOOTSTRAP_ADMIN_EMAIL") ?? "admin@starlink.local";
            var password = Environment.GetEnvironmentVariable("STARLINK_BOOTSTRAP_ADMIN_PASSWORD") ?? "Aa1!" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(18));
            var account = new Account { UserName = email, Email = email };
            var result = await users.CreateAsync(account, password);
            if (!result.Succeeded) throw new InvalidOperationException("Cannot initialize administrator: " + string.Join("; ", result.Errors.Select(e => e.Description)));
            await users.AddToRoleAsync(account, "Admin"); await users.AddToRoleAsync(account, "Teacher");
            db.Profiles.Add(new Profile { Id = account.Id, AccountId = account.Id, Name = "Workspace administrator", School = "GuroUP", Region = "NCR", Subject = "Administration", Role = "Admin" });
            db.Collections.Add(new Collection { OwnerId = account.Id });
            await db.SaveChangesAsync();
            var credentialPath = Path.Combine(paths.Root, "bootstrap-admin.txt");
            await File.WriteAllTextAsync(credentialPath, $"Administrator email: {email}\nInitial password: {password}\nThis file is private. Set your preferred initial credentials through STARLINK_BOOTSTRAP_ADMIN_EMAIL and STARLINK_BOOTSTRAP_ADMIN_PASSWORD before first initialization.\n");
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(credentialPath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            services.GetRequiredService<ILoggerFactory>().CreateLogger("Bootstrap").LogInformation("Initial administrator credentials saved privately to {Path}", credentialPath);
        }

        // Always guarantee the shared visitor demo teacher account exists so demo credentials never break.
        var demoAccount = await users.FindByEmailAsync(DemoTeacherEmail);
        if (demoAccount is null)
        {
            demoAccount = new Account { UserName = DemoTeacherEmail, Email = DemoTeacherEmail };
            var demoResult = await users.CreateAsync(demoAccount, DemoTeacherPassword);
            if (demoResult.Succeeded)
            {
                await users.AddToRoleAsync(demoAccount, "Teacher");
                db.Profiles.Add(new Profile
                {
                    Id = demoAccount.Id,
                    AccountId = demoAccount.Id,
                    Name = "Elena Bautista",
                    School = "San Pablo City Integrated High School",
                    Region = "CALABARZON",
                    Subject = "Science",
                    Bio = "Junior high STEM teacher exploring low-cost lab investigations, collaborative number talks, and practical peer coaching."
                });
                db.Collections.Add(new Collection { OwnerId = demoAccount.Id, Name = "Reading shelf" });
                await db.SaveChangesAsync();
            }
        }
        else if (!await db.Collections.AnyAsync(c => c.OwnerId == demoAccount.Id))
        {
            db.Collections.Add(new Collection { OwnerId = demoAccount.Id, Name = "Reading shelf" });
            await db.SaveChangesAsync();
        }

        // One-time showcase enrichment for both fresh and existing workspaces.
        if (!await db.Imports.AnyAsync(i => i.Id == "showcase-enrichment-v2"))
        {
            // Clean up legacy branding & leftover automated check user if present.
            var legacyAdminProfile = await db.Profiles.FirstOrDefaultAsync(p => p.School == "STAR-LINK");
            if (legacyAdminProfile is not null) legacyAdminProfile.School = "GuroUP";

            var checkUser = await users.FindByEmailAsync("guroup-check-20261122@example.test");
            if (checkUser is not null)
            {
                var hasOwnedContent = await db.Resources.AnyAsync(r => r.OwnerId == checkUser.Id)
                    || await db.Topics.AnyAsync(t => t.OwnerId == checkUser.Id)
                    || await db.Replies.AnyAsync(r => r.OwnerId == checkUser.Id);
                if (!hasOwnedContent)
                {
                    var checkProfile = await db.Profiles.SingleOrDefaultAsync(p => p.AccountId == checkUser.Id);
                    if (checkProfile is not null) db.Profiles.Remove(checkProfile);
                    await db.SaveChangesAsync();
                    await users.DeleteAsync(checkUser);
                }
            }

            // Enrich original r1..r5 metadata if still sparse.
            var baseSeed = LegacySeed.Seed();
            foreach (var sr in baseSeed.Resources)
            {
                var existing = await db.Resources.FindAsync(sr.Id);
                if (existing is not null && existing.IsSample)
                {
                    if (existing.GradeLevel == "All grades" && sr.GradeLevel != "All grades") existing.GradeLevel = sr.GradeLevel;
                    if (string.IsNullOrWhiteSpace(existing.Requirements)) existing.Requirements = sr.Requirements;
                    if (existing.License == "All rights reserved") existing.License = sr.License;
                    if (existing.DownloadCount == 0) existing.DownloadCount = sr.DownloadCount;
                    existing.Language = sr.Language;
                }
            }
            foreach (var st in baseSeed.Topics)
            {
                var existing = await db.Topics.FindAsync(st.Id);
                if (existing is not null && string.IsNullOrWhiteSpace(existing.Tags)) existing.Tags = st.Tags;
            }

            var (profiles, resources, topics, attachments) = LegacySeed.ShowcaseEnrichment();
            foreach (var p in profiles)
                if (!await db.Profiles.AnyAsync(x => x.Id == p.Id)) db.Profiles.Add(p);
            foreach (var r in resources)
                if (!await db.Resources.AnyAsync(x => x.Id == r.Id)) db.Resources.Add(r);
            foreach (var t in topics)
                if (!await db.Topics.AnyAsync(x => x.Id == t.Id)) db.Topics.Add(t);
            await db.SaveChangesAsync();

            // Attach real downloadable classroom guides to featured sample resources.
            var ownerForFiles = demoAccount?.Id ?? (await users.GetUsersInRoleAsync("Admin")).FirstOrDefault()?.Id;
            if (ownerForFiles is not null)
            {
                foreach (var att in attachments)
                {
                    var res = await db.Resources.FindAsync(att.ResourceId);
                    if (res is null || res.FileId is not null) continue;
                    var bytes = Encoding.UTF8.GetBytes(att.Content.Trim() + "\n");
                    var storageName = Guid.NewGuid().ToString("N") + ".txt";
                    await File.WriteAllBytesAsync(Path.Combine(paths.Files, storageName), bytes);
                    var asset = new FileAsset
                    {
                        OwnerId = ownerForFiles,
                        OriginalName = att.FileName,
                        StorageName = storageName,
                        ContentType = "text/plain; charset=utf-8",
                        Format = "TXT",
                        Size = bytes.Length
                    };
                    db.Files.Add(asset);
                    res.FileId = asset.Id;
                }
                await db.SaveChangesAsync();
            }

            // Seed initial endorsements & topic upvotes for demo account so engagement UI shines immediately.
            if (demoAccount is not null)
            {
                foreach (var rid in new[] { "r2", "r6", "r7", "r9" })
                {
                    if (await db.Resources.AnyAsync(r => r.Id == rid) && !await db.ResourceEndorsements.AnyAsync(e => e.ResourceId == rid && e.AccountId == demoAccount.Id))
                        db.ResourceEndorsements.Add(new ResourceEndorsement { ResourceId = rid, AccountId = demoAccount.Id });
                }
                foreach (var tid in new[] { "t2", "t4", "t6" })
                {
                    if (await db.Topics.AnyAsync(t => t.Id == tid) && !await db.TopicVotes.AnyAsync(v => v.TopicId == tid && v.AccountId == demoAccount.Id))
                        db.TopicVotes.Add(new TopicVote { TopicId = tid, AccountId = demoAccount.Id });
                }
            }

            db.Imports.Add(new() { Id = "showcase-enrichment-v2" });
            await db.SaveChangesAsync();
        }
    }
    public static async Task<string> Backup(AppDb db, WorkspacePaths paths)
    {
        var stem = $"starlink-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}";
        var snapshot = Path.Combine(paths.Backups, stem + ".db");
        await using (var source = new SqliteConnection(db.Database.GetConnectionString()))
        await using (var destination = new SqliteConnection($"Data Source={snapshot}"))
        {
            await source.OpenAsync(); await destination.OpenAsync(); source.BackupDatabase(destination);
        }
        var zip = Path.Combine(paths.Backups, stem + ".zip");
        try
        {
            using var archive = ZipFile.Open(zip, ZipArchiveMode.Create);
            archive.CreateEntryFromFile(snapshot, "starlink.db");
            foreach (var file in Directory.EnumerateFiles(paths.Files)) archive.CreateEntryFromFile(file, "files/" + Path.GetFileName(file));
            var manifest = archive.CreateEntry("RESTORE.txt");
            using var writer = new StreamWriter(manifest.Open());
            await writer.WriteAsync("Stop GuroUP. Extract starlink.db and the files directory into a new STARLINK_DATA_DIR, preserve your separate administrator credentials, and start the same application version. Do not overwrite a running database. Accounts, publications, collections, reports, decisions, and notifications are included.\n");
        }
        finally { File.Delete(snapshot); }
        return zip;
    }
}
