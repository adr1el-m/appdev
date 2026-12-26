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

        // Initial showcase enrichment v2 (preserved for incremental compatibility).
        if (!await db.Imports.AnyAsync(i => i.Id == "showcase-enrichment-v2"))
        {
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

            var ownerForFiles = demoAccount?.Id ?? (await users.GetUsersInRoleAsync("Admin")).FirstOrDefault()?.Id;
            if (ownerForFiles is not null)
            {
                foreach (var att in attachments)
                    await EnsureAttachmentAsync(db, paths, att, ownerForFiles);
                await db.SaveChangesAsync();
            }

            db.Imports.Add(new() { Id = "showcase-enrichment-v2" });
            await db.SaveChangesAsync();
        }

        // Comprehensive 17-region national staffroom enrichment (v3) for recording-ready realism.
        if (!await db.Imports.AnyAsync(i => i.Id == "showcase-enrichment-v3"))
        {
            var now = DateTimeOffset.UtcNow;

            // 1. Reconcile demo teacher profile if an older database still had "Demo Educator".
            if (demoAccount is not null)
            {
                var demoProfile = await db.Profiles.SingleOrDefaultAsync(p => p.AccountId == demoAccount.Id);
                if (demoProfile is not null && (demoProfile.Name == "Demo Educator" || string.IsNullOrWhiteSpace(demoProfile.Subject)))
                {
                    demoProfile.Name = "Elena Bautista";
                    demoProfile.School = "San Pablo City Integrated High School";
                    demoProfile.Region = "CALABARZON";
                    demoProfile.Subject = "Science";
                    demoProfile.Bio = "Junior high STEM teacher exploring low-cost lab investigations, collaborative number talks, and practical peer coaching.";
                    await db.Resources.Where(x => x.OwnerId == demoAccount.Id).ExecuteUpdateAsync(x => x.SetProperty(r => r.Author, "Elena Bautista"));
                    await db.Topics.Where(x => x.OwnerId == demoAccount.Id).ExecuteUpdateAsync(x => x.SetProperty(t => t.Author, "Elena Bautista"));
                    await db.Replies.Where(x => x.OwnerId == demoAccount.Id).ExecuteUpdateAsync(x => x.SetProperty(r => r.Author, "Elena Bautista"));
                    await db.SaveChangesAsync();
                }
            }

            // 2. Refresh download counts on legacy items & keep t4 right at the top of Solved discussions.
            var refreshedDownloads = new Dictionary<string, int>
            {
                ["r1"] = 112, ["r2"] = 146, ["r3"] = 89, ["r4"] = 84, ["r5"] = 129,
                ["r6"] = 134, ["r7"] = 124, ["r8"] = 98, ["r9"] = 158, ["r10"] = 86, ["r11"] = 71, ["r12"] = 105
            };
            foreach (var (rid, count) in refreshedDownloads)
            {
                var existingRes = await db.Resources.FindAsync(rid);
                if (existingRes is not null && existingRes.DownloadCount < count)
                    existingRes.DownloadCount = count;
            }
            var t4 = await db.Topics.FindAsync("t4");
            if (t4 is not null)
            {
                t4.CreatedAt = now.AddHours(-2);
                t4.UpdatedAt = now.AddHours(-1);
            }

            // 3. Seed 8 more regional demonstration profiles + 18 registered fellow educator accounts across all 17 regions.
            var v3 = LegacySeed.ShowcaseEnrichmentV3();
            foreach (var sp in v3.SampleProfiles)
                if (!await db.Profiles.AnyAsync(x => x.Id == sp.Id)) db.Profiles.Add(sp);
            await db.SaveChangesAsync();

            var peerIdsByName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var peerAccountIds = new List<string>();
            foreach (var peer in v3.PeerAccounts)
            {
                var acc = await users.FindByEmailAsync(peer.Email);
                if (acc is null)
                {
                    acc = new Account { UserName = peer.Email, Email = peer.Email, CreatedAt = DateTime.UtcNow.AddDays(-Random.Shared.Next(12, 75)) };
                    var pw = "Gu1!" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
                    var created = await users.CreateAsync(acc, pw);
                    if (!created.Succeeded) continue;
                    await users.AddToRoleAsync(acc, "Teacher");
                }
                peerAccountIds.Add(acc.Id);
                peerIdsByName[peer.Profile.Name] = acc.Id;
                if (!await db.Profiles.AnyAsync(p => p.AccountId == acc.Id))
                {
                    db.Profiles.Add(new Profile
                    {
                        Id = acc.Id,
                        AccountId = acc.Id,
                        Name = peer.Profile.Name,
                        School = peer.Profile.School,
                        Region = peer.Profile.Region,
                        Subject = peer.Profile.Subject,
                        Bio = peer.Profile.Bio,
                        IsSample = false
                    });
                }
            }
            await db.SaveChangesAsync();

            // 4. Add 28 new regional resources, 17 new discussions, and rich follow-up replies on existing threads.
            foreach (var r in v3.Resources)
            {
                if (!r.IsSample && peerIdsByName.TryGetValue(r.Author, out var ownerId))
                    r.OwnerId = ownerId;
                if (!await db.Resources.AnyAsync(x => x.Id == r.Id))
                    db.Resources.Add(r);
            }
            await db.SaveChangesAsync();

            foreach (var t in v3.Topics)
            {
                if (peerIdsByName.TryGetValue(t.Author, out var topicOwner))
                    t.OwnerId = topicOwner;
                foreach (var reply in t.Replies)
                {
                    reply.TopicId = t.Id;
                    if (peerIdsByName.TryGetValue(reply.Author, out var replyOwner))
                        reply.OwnerId = replyOwner;
                }
                if (!await db.Topics.AnyAsync(x => x.Id == t.Id))
                    db.Topics.Add(t);
            }
            await db.SaveChangesAsync();

            foreach (var er in v3.ExtraReplies)
            {
                if (!await db.Replies.AnyAsync(x => x.Id == er.Id) && await db.Topics.AnyAsync(x => x.Id == er.TopicId))
                {
                    db.Replies.Add(new Reply
                    {
                        Id = er.Id,
                        TopicId = er.TopicId,
                        OwnerId = peerIdsByName.GetValueOrDefault(er.Author),
                        Author = er.Author,
                        Body = er.Body,
                        CreatedAt = now.AddHours(-er.HoursAgo)
                    });
                }
            }
            await db.SaveChangesAsync();

            var t1 = await db.Topics.FindAsync("t1");
            if (t1 is not null && t1.HelpfulReplyId is null && await db.Replies.AnyAsync(r => r.Id == "x1b"))
                t1.HelpfulReplyId = "x1b";
            var t2 = await db.Topics.FindAsync("t2");
            if (t2 is not null && t2.HelpfulReplyId is null && await db.Replies.AnyAsync(r => r.Id == "x2b"))
                t2.HelpfulReplyId = "x2b";
            await db.SaveChangesAsync();

            // 5. Attach real PDF, DOCX, and TXT files to every published resource so zero resources lack an attachment.
            var fallbackFileOwner = demoAccount?.Id ?? (await users.GetUsersInRoleAsync("Admin")).FirstOrDefault()?.Id;
            if (fallbackFileOwner is not null)
            {
                foreach (var att in v3.Attachments)
                {
                    var targetRes = await db.Resources.FindAsync(att.ResourceId);
                    var fileOwner = targetRes?.OwnerId ?? fallbackFileOwner;
                    await EnsureAttachmentAsync(db, paths, att, fileOwner);
                }
                await db.SaveChangesAsync();
            }

            // 6. Seed relational endorsements & topic upvotes across registered teacher accounts.
            var voterPool = new List<string>();
            if (demoAccount is not null) voterPool.Add(demoAccount.Id);
            voterPool.AddRange(peerAccountIds);
            voterPool = voterPool.Distinct().ToList();

            var demoMustEndorse = new HashSet<string> { "r2", "r6", "r7", "r9", "r16", "r20" };
            foreach (var (rid, target) in v3.EndorsementTargets)
            {
                if (!await db.Resources.AnyAsync(r => r.Id == rid)) continue;
                var selected = SelectVoters(voterPool, rid, target, demoAccount?.Id, demoMustEndorse.Contains(rid));
                foreach (var uid in selected)
                {
                    if (!await db.ResourceEndorsements.AnyAsync(e => e.ResourceId == rid && e.AccountId == uid))
                        db.ResourceEndorsements.Add(new ResourceEndorsement { ResourceId = rid, AccountId = uid, CreatedAt = now.AddHours(-Random.Shared.Next(2, 160)) });
                }
            }

            var demoMustVote = new HashSet<string> { "t2", "t4", "t6", "t9" };
            foreach (var (tid, target) in v3.TopicVoteTargets)
            {
                if (!await db.Topics.AnyAsync(t => t.Id == tid)) continue;
                var selected = SelectVoters(voterPool, tid, target, demoAccount?.Id, demoMustVote.Contains(tid));
                foreach (var uid in selected)
                {
                    if (!await db.TopicVotes.AnyAsync(v => v.TopicId == tid && v.AccountId == uid))
                        db.TopicVotes.Add(new TopicVote { TopicId = tid, AccountId = uid, CreatedAt = now.AddHours(-Random.Shared.Next(2, 120)) });
                }
            }
            await db.SaveChangesAsync();

            // 7. Populate Elena Bautista's (demoAccount) Saved resources, Collections, My contributions, and Notifications.
            if (demoAccount is not null)
            {
                var primaryShelf = await db.Collections.OrderBy(c => c.CreatedAt).FirstAsync(c => c.OwnerId == demoAccount.Id);
                foreach (var savedId in new[] { "r7", "r1", "r2", "r16" })
                {
                    if (await db.Resources.AnyAsync(r => r.Id == savedId) && !await db.Bookmarks.AnyAsync(b => b.CollectionId == primaryShelf.Id && b.ResourceId == savedId))
                        db.Bookmarks.Add(new Bookmark { CollectionId = primaryShelf.Id, ResourceId = savedId });
                }

                async Task EnsureCollectionAsync(string name, string[] rids)
                {
                    var col = await db.Collections.FirstOrDefaultAsync(c => c.OwnerId == demoAccount.Id && c.Name == name);
                    if (col is null)
                    {
                        col = new Collection { OwnerId = demoAccount.Id, Name = name };
                        db.Collections.Add(col);
                        await db.SaveChangesAsync();
                    }
                    foreach (var rid in rids)
                    {
                        if (await db.Resources.AnyAsync(r => r.Id == rid) && !await db.Bookmarks.AnyAsync(b => b.CollectionId == col.Id && b.ResourceId == rid))
                            db.Bookmarks.Add(new Bookmark { CollectionId = col.Id, ResourceId = rid });
                    }
                }

                await EnsureCollectionAsync("Grade 7 Quarter 3 — Force & Motion", ["r7", "r13", "r37"]);
                await EnsureCollectionAsync("LAC Peer Coaching Toolkit", ["r5", "r27", "r18"]);
                await db.SaveChangesAsync();

                // Upgrade any existing generic demo upload if present
                var legacyDemoUpload = await db.Resources.FirstOrDefaultAsync(r => r.OwnerId == demoAccount.Id && r.Title == "Classroom observation worksheet");
                // Include the original public walkthrough on a new demo volume, without copying local accounts.
                var walkthrough = Path.Combine(contentRoot, "classroom-walkthrough.pdf");
                const string walkthroughId = "83a76b119d344876852ed3336d6ce1dd";
                if (legacyDemoUpload is null && File.Exists(walkthrough) && !await db.Resources.AnyAsync(r => r.Id == walkthroughId))
                {
                    var file = new FileAsset
                    {
                        OwnerId = demoAccount.Id, OriginalName = Path.GetFileName(walkthrough),
                        StorageName = Guid.NewGuid().ToString("N") + ".pdf",
                        ContentType = "application/pdf", Format = "PDF", Size = new FileInfo(walkthrough).Length
                    };
                    File.Copy(walkthrough, Path.Combine(paths.Files, file.StorageName));
                    db.Files.Add(file);
                    legacyDemoUpload = new Resource
                    {
                        Id = walkthroughId, OwnerId = demoAccount.Id, FileId = file.Id,
                        Author = "Elena Bautista", Status = "Published",
                        CreatedAt = now.AddDays(-30), UpdatedAt = now.AddDays(-30)
                    };
                    db.Resources.Add(legacyDemoUpload);
                    const string questionId = "0cb5c1116c754627a1eb9139353e1eed";
                    db.Topics.Add(new Topic
                    {
                        Id = questionId, ResourceId = walkthroughId, Author = legacyDemoUpload.Author,
                        OwnerId = demoAccount.Id, Region = "NCR", Tags = "science, offline",
                        Title = "How can we fit this activity into a 40-minute class?",
                        Body = "Demonstration question: How would you divide observation and discussion time for a large Grade 7 class?",
                        CreatedAt = now.AddDays(-30), UpdatedAt = now.AddDays(-30),
                        Replies = [new Reply
                        {
                            Id = "74854d481ba1475786bbe1315f2fe328", TopicId = questionId,
                            Author = legacyDemoUpload.Author, OwnerId = demoAccount.Id, CreatedAt = now.AddDays(-30),
                            Body = "Demonstration reply: allow 5 minutes for setup, 15 for observations, 10 for pair comparisons, and 10 for class discussion."
                        }]
                    });
                    if (t1 is not null && !await db.Replies.AnyAsync(x => x.Id == "af8822030a8246f7a48a2a5104101f05"))
                        db.Replies.Add(new Reply
                        {
                            Id = "af8822030a8246f7a48a2a5104101f05", TopicId = t1.Id,
                            Author = "Alex Rivera", CreatedAt = now.AddDays(-30),
                            Body = "Demo validation, 21 November: printed observation cards can support an offline comparison activity."
                        });
                }
                if (legacyDemoUpload is not null)
                {
                    legacyDemoUpload.Title = "Classroom observation & peer-coaching note sheet";
                    legacyDemoUpload.Region = "CALABARZON";
                    legacyDemoUpload.Subject = "Professional learning";
                    legacyDemoUpload.Type = "Guide";
                    legacyDemoUpload.GradeLevel = "All grades";
                    legacyDemoUpload.Language = "English / Filipino";
                    legacyDemoUpload.Requirements = "Offline, Low-print";
                    legacyDemoUpload.License = "CC BY 4.0";
                    legacyDemoUpload.DownloadCount = Math.Max(legacyDemoUpload.DownloadCount, 49);
                    legacyDemoUpload.Summary = "One-page peer learning-walk observation sheet focused on capturing student dialogue and formative checks during 45-minute public school periods.";
                }

                // My contributions item 1: Published + Unpublished working draft (PendingJson) to visually demonstrate separate draft storage!
                if (!await db.Resources.AnyAsync(r => r.Id == "demo-conductivity-g8"))
                {
                    var condAtt = new SeedAttachment(
                        "demo-conductivity-g8",
                        "pencil-lead-conductivity-tester-g8.pdf",
                        """
                        MATERIALS PER GROUP: 9V battery + clip, 330-ohm resistor, 1 red LED, two #2 wooden pencils sharpened at both ends (graphite electrodes), masking tape, plastic medicine cups as micro-wells.
                        TEST SOLUTIONS (5 DROPS EACH): Distilled water, salt water, sugar solution, calamansi juice, baking soda solution.
                        OBSERVATION TABLE: Record LED brightness (Off / Dim / Bright) and classify electrolytes vs. non-electrolytes.
                        """,
                        "PDF",
                        "Elena Bautista · San Pablo City Integrated High School (CALABARZON) · Grade 8 Science");
                    var asset = await CreateAssetAsync(db, paths, condAtt, demoAccount.Id);
                    var pending = new ResourceInput(
                        "Improvised conductivity tester using pencil-lead electrodes (v2 with 55-learner rubric)",
                        "Science", "CALABARZON", "Lesson plan",
                        "Updated draft adds a 4-point safety & cleanup rubric for 11-group sections and replaces glass beakers with recycled plastic micro-wells.",
                        "Grade 8", "English / Filipino", "Offline, Local materials, Large class", "CC BY 4.0", asset.Id, 2);
                    db.Resources.Add(new Resource
                    {
                        Id = "demo-conductivity-g8",
                        OwnerId = demoAccount.Id,
                        Author = "Elena Bautista",
                        Title = "Improvised conductivity tester using pencil-lead electrodes",
                        Subject = "Science",
                        Region = "CALABARZON",
                        Type = "Lesson plan",
                        GradeLevel = "Grade 8",
                        Language = "English / Filipino",
                        Requirements = "Offline, Local materials, Large class",
                        License = "CC BY 4.0",
                        Status = "Published",
                        FileId = asset.Id,
                        PendingJson = JsonSerializer.Serialize(pending),
                        DownloadCount = 67,
                        Revision = 2,
                        CreatedAt = now.AddDays(-8),
                        UpdatedAt = now.AddHours(-14),
                        Summary = "Microscale electrolyte investigation using sharpened #2 pencil graphite rods, a 9V battery, and an LED indicator — zero laboratory glassware needed."
                    });
                }

                // My contributions item 2: Private working Draft (excluded from public library)
                if (!await db.Resources.AnyAsync(r => r.Id == "demo-waves-draft-g7"))
                {
                    var draftAtt = new SeedAttachment(
                        "demo-waves-draft-g7",
                        "quarter3-waves-sound-diagnostic-draft.txt",
                        """
                        WORKING DRAFT — GRADE 7 WAVES & SOUND DIAGNOSTIC ITEM BANK
                        Author: Elena Bautista · San Pablo City Integrated High School (CALABARZON)

                        1. Slinky / Rope Pulse Check: Distinguish transverse vs. longitudinal particle motion.
                        2. Tin-Can String Telephone Variables: Predict how taut vs. slack string changes clarity.
                        3. TODO before publishing: Add 5-item bilingual Tagalog/English misconception key.
                        """);
                    var asset = await CreateAssetAsync(db, paths, draftAtt, demoAccount.Id);
                    db.Resources.Add(new Resource
                    {
                        Id = "demo-waves-draft-g7",
                        OwnerId = demoAccount.Id,
                        Author = "Elena Bautista",
                        Title = "Quarter 3 diagnostic item bank — Waves & Sound",
                        Subject = "Science",
                        Region = "CALABARZON",
                        Type = "Teaching resource",
                        GradeLevel = "Grade 7",
                        Language = "English / Filipino",
                        Requirements = "Offline, Low-print, Large class",
                        License = "CC BY 4.0",
                        Status = "Draft",
                        FileId = asset.Id,
                        Revision = 1,
                        CreatedAt = now.AddHours(-10),
                        UpdatedAt = now.AddHours(-3),
                        Summary = "Working draft of a 10-minute pre/post diagnostic checking mechanical wave misconceptions using rope pulses and tin-can string phones."
                    });
                }

                // My contributions item 3: Archived resource (demonstrates reversible archiving)
                if (!await db.Resources.AnyAsync(r => r.Id == "demo-archived-safety"))
                {
                    db.Resources.Add(new Resource
                    {
                        Id = "demo-archived-safety",
                        OwnerId = demoAccount.Id,
                        Author = "Elena Bautista",
                        Title = "Early prototype: Classroom lab safety slip (SY 2024–2025)",
                        Subject = "Science",
                        Region = "CALABARZON",
                        Type = "Guide",
                        GradeLevel = "Grade 7",
                        Language = "English",
                        Requirements = "Offline, Low-print",
                        License = "CC0",
                        Status = "Archived",
                        Revision = 3,
                        CreatedAt = now.AddDays(-45),
                        UpdatedAt = now.AddDays(-20),
                        Summary = "Superseded single-column parent safety acknowledgment slip from last school year; archived while preparing bilingual SY 2026–2027 edition."
                    });
                }
                await db.SaveChangesAsync();

                // Endorse Elena's published resource from peers so it shows authentic engagement
                if (await db.Resources.AnyAsync(r => r.Id == "demo-conductivity-g8"))
                {
                    foreach (var uid in peerAccountIds.Take(9))
                    {
                        if (!await db.ResourceEndorsements.AnyAsync(e => e.ResourceId == "demo-conductivity-g8" && e.AccountId == uid))
                            db.ResourceEndorsements.Add(new ResourceEndorsement { ResourceId = "demo-conductivity-g8", AccountId = uid, CreatedAt = now.AddHours(-Random.Shared.Next(3, 72)) });
                    }
                }

                // Notifications for Elena Bautista (2 unread + 3 read)
                if (!await db.Notifications.AnyAsync(n => n.AccountId == demoAccount.Id))
                {
                    db.Notifications.AddRange(
                        new Notification { AccountId = demoAccount.Id, IsRead = false, CreatedAt = now.AddHours(-2), Url = "/resources/demo-conductivity-g8", Message = "Camille Soriano found your resource useful in class: Improvised conductivity tester using pencil-lead electrodes" },
                        new Notification { AccountId = demoAccount.Id, IsRead = false, CreatedAt = now.AddHours(-4), Url = "/discussions/t4", Message = "Noel Bacalso replied to a discussion you follow: Best low-print formative checks for 55-student sections?" },
                        new Notification { AccountId = demoAccount.Id, IsRead = true, CreatedAt = now.AddHours(-14), Url = "/resources/r7", Message = "A saved resource was updated: Zero-lab physics: Forces & motion with bottle caps" },
                        new Notification { AccountId = demoAccount.Id, IsRead = true, CreatedAt = now.AddDays(-1), Url = "/discussions/t9", Message = "Hernan Delgado's reply was marked helpful in: Safe disposal and storage of household chemistry indicators" },
                        new Notification { AccountId = demoAccount.Id, IsRead = true, CreatedAt = now.AddDays(-2), Url = "/resources/r16", Message = "Camille Soriano published a Science lesson plan in NCR: Microscale acid-base titration with purple cabbage drops" }
                    );
                }
                await db.SaveChangesAsync();
            }

            // 8. Seed traceable Moderation history (1 resolved report + 1 open review item) so Admin Moderation Queue & Insights look authentic.
            var adminUser = (await users.GetUsersInRoleAsync("Admin")).FirstOrDefault();
            if (adminUser is not null && peerAccountIds.Count >= 2 && !await db.Reports.AnyAsync())
            {
                var resolvedReport = new ContentReport
                {
                    Id = "rep-sample-resolved",
                    ReporterId = peerAccountIds[0],
                    TargetType = "topic",
                    TargetId = "t17",
                    Reason = "Personal information",
                    Detail = "Checking that no student names or home addresses are included in the proposed barangay DRRM walk notes.",
                    Status = "Resolved",
                    Decision = "Dismiss",
                    DecisionNote = "Reviewed attachment and discussion prompt: only public street markers and anonymized tally cards are referenced; no learner PII present.",
                    ResolvedById = adminUser.Id,
                    CreatedAt = now.AddDays(-2),
                    ResolvedAt = now.AddDays(-2).AddHours(2),
                    Revision = 2
                };
                db.Reports.Add(resolvedReport);
                db.ModerationActions.Add(new ModerationAction
                {
                    ActorId = adminUser.Id,
                    ReportId = resolvedReport.Id,
                    Action = "Dismiss",
                    Note = resolvedReport.DecisionNote!,
                    CreatedAt = resolvedReport.ResolvedAt!.Value
                });

                db.Reports.Add(new ContentReport
                {
                    Id = "rep-sample-open",
                    ReporterId = peerAccountIds[1],
                    TargetType = "topic",
                    TargetId = "t22",
                    Reason = "Other",
                    Detail = "Suggest adding a pinned electrical isolation disclaimer before teachers accept donated household cords for TLE shop diagnostics.",
                    Status = "Open",
                    CreatedAt = now.AddHours(-3),
                    Revision = 1
                });
                await db.SaveChangesAsync();
            }

            db.Imports.Add(new() { Id = "showcase-enrichment-v3" });
            await db.SaveChangesAsync();
        }
    }

    private static async Task<FileAsset> CreateAssetAsync(AppDb db, WorkspacePaths paths, SeedAttachment att, string ownerId)
    {
        var (bytes, contentType, format, ext) = LegacySeed.BuildAttachmentBytes(att);
        var storageName = Guid.NewGuid().ToString("N") + ext;
        await File.WriteAllBytesAsync(Path.Combine(paths.Files, storageName), bytes);
        var asset = new FileAsset
        {
            OwnerId = ownerId,
            OriginalName = att.FileName,
            StorageName = storageName,
            ContentType = contentType,
            Format = format,
            Size = bytes.Length
        };
        db.Files.Add(asset);
        return asset;
    }

    private static async Task EnsureAttachmentAsync(AppDb db, WorkspacePaths paths, SeedAttachment att, string ownerId)
    {
        var res = await db.Resources.FindAsync(att.ResourceId);
        if (res is null || res.FileId is not null) return;
        var asset = await CreateAssetAsync(db, paths, att, ownerId);
        res.FileId = asset.Id;
    }

    private static List<string> SelectVoters(List<string> pool, string seedKey, int count, string? demoId, bool includeDemo)
    {
        if (pool.Count == 0 || count <= 0) return [];
        var target = Math.Min(count, pool.Count);
        var result = new List<string>();
        if (includeDemo && demoId is not null && pool.Contains(demoId))
            result.Add(demoId);
        var offset = Math.Abs(seedKey.Aggregate(17, (acc, ch) => acc * 31 + ch)) % pool.Count;
        for (var i = 0; i < pool.Count && result.Count < target; i++)
        {
            var candidate = pool[(offset + i) % pool.Count];
            if (!result.Contains(candidate))
                result.Add(candidate);
        }
        return result;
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
