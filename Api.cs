using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.IO.Compression;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace StarLink;
public static partial class Api
{
    public static readonly string[] Regions = ["NCR", "Cordillera Administrative Region", "Ilocos Region", "Cagayan Valley", "Central Luzon", "CALABARZON", "MIMAROPA", "Bicol Region", "Western Visayas", "Central Visayas", "Eastern Visayas", "Zamboanga Peninsula", "Northern Mindanao", "Davao Region", "SOCCSKSARGEN", "Caraga", "BARMM"];
    public static readonly string[] ResourceTypes = ["Teaching resource", "Action research", "Lesson plan", "Extension project", "Guide"];
    public static readonly string[] Licenses = ["All rights reserved", "CC BY 4.0", "CC BY-SA 4.0", "CC0"];
    public static readonly string[] Requirements = ["Offline", "Low-print", "Large class", "Local materials", "Projector"];
    public static readonly string[] Grades = ["All grades", "Kindergarten", .. Enumerable.Range(1, 12).Select(x => $"Grade {x}"), "Higher education"];
    static string? U(HttpContext c) => c.User.FindFirstValue(ClaimTypes.NameIdentifier);
    static bool Admin(HttpContext c) => c.User.IsInRole("Admin");
    static string Text(string? s) => (s ?? "").Trim();
    static IResult Error(string message, int status = 400, object? fields = null) => Results.Json(new { message, fields }, statusCode: status);
    static bool Length(string? s, int max) => s is null || s.Length <= max;
    static bool Owner(string? owner, HttpContext c) => owner is not null && owner == U(c);
    static bool CanRead(Resource r, HttpContext c) => r.Status == "Published" || Owner(r.OwnerId, c) || Admin(c);
    static ResourceInput Working(Resource r) => r.PendingJson is not null ? JsonSerializer.Deserialize<ResourceInput>(r.PendingJson)! with { Revision = r.Revision } : new(r.Title, r.Subject, r.Region, r.Type, r.Summary, r.GradeLevel, r.Language, r.Requirements, r.License, r.FileId, r.Revision);
    static object? FileView(FileAsset? f) => f is null ? null : new { f.Id, name = f.OriginalName, f.ContentType, f.Format, f.Size };
    static object ResourceView(Resource r, Dictionary<string, FileAsset> files, HttpContext c, bool preview = false, Dictionary<string, int>? endorsements = null, HashSet<string>? myEndorsements = null, Dictionary<string, int>? discussionCounts = null)
    {
        var w = preview && Owner(r.OwnerId, c) ? Working(r) : new ResourceInput(r.Title, r.Subject, r.Region, r.Type, r.Summary, r.GradeLevel, r.Language, r.Requirements, r.License, r.FileId, r.Revision);
        var f = w.FileId is not null ? files.GetValueOrDefault(w.FileId) : null;
        return new { r.Id, r.OwnerId, w.Title, w.Subject, w.Region, w.Type, w.Summary, w.GradeLevel, w.Language, w.Requirements, w.License, fileId = w.FileId, file = FileView(f), format = f?.Format ?? "Summary", r.Author, r.Status, r.IsSample, r.CreatedAt, r.UpdatedAt, r.Revision, downloadCount = r.DownloadCount, endorsementCount = endorsements?.GetValueOrDefault(r.Id) ?? 0, endorsed = myEndorsements?.Contains(r.Id) ?? false, discussionCount = discussionCounts?.GetValueOrDefault(r.Id) ?? 0, hasDraft = r.PendingJson is not null, canEdit = Owner(r.OwnerId, c), url = $"/resources/{r.Id}" };
    }
    static void Apply(Resource r, ResourceInput w)
    {
        r.Title = Text(w.Title); r.Subject = Text(w.Subject); r.Region = Text(w.Region); r.Type = Text(w.Type);
        r.Summary = Text(w.Summary); r.GradeLevel = Text(w.GradeLevel); r.Language = Text(w.Language);
        r.Requirements = Text(w.Requirements); r.License = Text(w.License); r.FileId = string.IsNullOrWhiteSpace(w.FileId) ? null : w.FileId;
    }
    static ResourceInput Normalize(ResourceInput w) => w with { Title = Text(w.Title), Subject = Text(w.Subject), Region = Text(w.Region), Type = string.IsNullOrWhiteSpace(w.Type) ? "Teaching resource" : Text(w.Type), Summary = Text(w.Summary), GradeLevel = string.IsNullOrWhiteSpace(w.GradeLevel) ? "All grades" : Text(w.GradeLevel), Language = string.IsNullOrWhiteSpace(w.Language) ? "English" : Text(w.Language), License = string.IsNullOrWhiteSpace(w.License) ? "All rights reserved" : Text(w.License), Requirements = string.Join(", ", Text(w.Requirements).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct()), FileId = string.IsNullOrWhiteSpace(w.FileId) ? null : w.FileId };
    static Dictionary<string, string> ResourceErrors(ResourceInput w, bool publish)
    {
        var e = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(w.Title) || !Length(w.Title, 140)) e["title"] = "Use a title between 1 and 140 characters.";
        if (!Length(w.Summary, 4000)) e["summary"] = "The summary must be at most 4,000 characters.";
        if (!Length(w.Subject, 140)) e["subject"] = "The subject is too long.";
        if (!Regions.Contains(w.Region) && (publish || !string.IsNullOrWhiteSpace(w.Region))) e["region"] = "Choose a supported region.";
        if (!ResourceTypes.Contains(w.Type)) e["type"] = "Choose a supported resource type.";
        if (!Grades.Contains(w.GradeLevel)) e["gradeLevel"] = "Choose a supported grade level.";
        if (string.IsNullOrWhiteSpace(w.Language) || !Length(w.Language, 80)) e["language"] = "Provide a language up to 80 characters.";
        if (!Licenses.Contains(w.License)) e["license"] = "Choose a supported usage permission.";
        if (Text(w.Requirements).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Any(x => !Requirements.Contains(x))) e["requirements"] = "Choose supported classroom requirements.";
        if (publish && string.IsNullOrWhiteSpace(w.Subject)) e["subject"] = "A subject is required to publish.";
        if (publish && string.IsNullOrWhiteSpace(w.Summary)) e["summary"] = "Add a summary before publishing.";
        if (publish && w.FileId is null) e["fileId"] = "Attach a PDF, DOCX, or text document before publishing.";
        return e;
    }
    static async Task Notify(AppDb db, IEnumerable<string?> accounts, string? actor, string message, string url)
    {
        var ids = accounts.Where(x => x is not null && x != actor).Distinct().Cast<string>().ToList();
        var actual = await db.Users.Where(u => ids.Contains(u.Id)).Select(u => u.Id).ToListAsync();
        foreach (var id in actual) db.Notifications.Add(new Notification { AccountId = id, Message = message, Url = url });
    }
    static async Task<Profile> Me(AppDb db, HttpContext c) => await db.Profiles.SingleAsync(p => p.AccountId == U(c));
    static IQueryable<Topic> PublicTopics(AppDb db) => db.Topics.Where(t => !t.IsHidden && (t.ResourceId == null || db.Resources.Any(r => r.Id == t.ResourceId && r.Status == "Published")));
    static object TopicView(Topic t, HttpContext c, HashSet<string> follows, Dictionary<string, int>? votes = null, HashSet<string>? myVotes = null) => new { t.Id, t.OwnerId, t.ResourceId, t.Title, t.Body, t.Region, t.Author, t.Tags, t.IsHidden, t.CreatedAt, t.UpdatedAt, t.Revision, helpfulReplyId = t.Replies.Any(r => r.Id == t.HelpfulReplyId && !r.IsHidden) ? t.HelpfulReplyId : null, following = follows.Contains(t.Id), voteCount = votes?.GetValueOrDefault(t.Id) ?? 0, voted = myVotes?.Contains(t.Id) ?? false, canEdit = Owner(t.OwnerId, c), url = $"/discussions/{t.Id}", replies = t.Replies.Where(r => !r.IsHidden).OrderBy(r => r.CreatedAt).Select(r => new { r.Id, r.TopicId, r.OwnerId, r.Author, r.Body, r.CreatedAt, r.UpdatedAt, r.Revision, canEdit = Owner(r.OwnerId, c) }) };
    public static void Map(WebApplication app)
    {
        app.MapGet("/api/health", async (AppDb db) =>
        {
            await db.Imports.AsNoTracking().AnyAsync();
            return Results.Ok(new { status = "ok", app = "GuroUP", storage = "SQLite", version = 2,
                host = Environment.GetEnvironmentVariable("RAILWAY_SERVICE_ID") is null ? "local" : "railway" });
        });
        app.MapGet("/api/options", () => Results.Ok(new { regions = Regions, resourceTypes = ResourceTypes, grades = Grades, licenses = Licenses, requirements = Requirements }));
        app.MapGet("/api/session", async (HttpContext c, IAntiforgery anti, UserManager<Account> users, AppDb db) =>
        {
            var account = await users.GetUserAsync(c.User); var token = anti.GetAndStoreTokens(c).RequestToken;
            if (account is null) return Results.Ok(new { authenticated = false, csrfToken = token });
            var profile = await db.Profiles.SingleAsync(p => p.AccountId == account.Id);
            return Results.Ok(new { authenticated = true, csrfToken = token, account = new { account.Id, account.Email, roles = await users.GetRolesAsync(account) }, profile });
        });
        app.MapPost("/api/auth/register", async (RegisterInput input, UserManager<Account> users, SignInManager<Account> signIn, AppDb db) =>
        {
            var fields = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(input.Email) || !new EmailAddressAttribute().IsValid(input.Email) || input.Email.Length > 254) fields["email"] = "Enter a valid email address.";
            if (string.IsNullOrWhiteSpace(input.Name) || !Length(input.Name, 140)) fields["name"] = "Enter your name (up to 140 characters).";
            if (string.IsNullOrWhiteSpace(input.School) || !Length(input.School, 140)) fields["school"] = "Enter your school (up to 140 characters).";
            if (!Regions.Contains(input.Region)) fields["region"] = "Choose your region.";
            if (input.Password is null || input.Password.Length > 128) fields["password"] = "Use a password of at most 128 characters.";
            if (fields.Count > 0) return Error("Check the highlighted fields.", fields: fields);
            await using var tx = await db.Database.BeginTransactionAsync();
            var account = new Account { Email = input.Email.Trim(), UserName = input.Email.Trim() };
            var result = await users.CreateAsync(account, input.Password!);
            if (!result.Succeeded) return Error(string.Join(" ", result.Errors.Select(e => e.Description)));
            var role = await users.AddToRoleAsync(account, "Teacher"); if (!role.Succeeded) throw new InvalidOperationException("Could not assign teacher role.");
            db.Profiles.Add(new Profile { Id = account.Id, AccountId = account.Id, Name = input.Name.Trim(), School = input.School.Trim(), Region = input.Region });
            db.Collections.Add(new Collection { OwnerId = account.Id });
            await db.SaveChangesAsync(); await tx.CommitAsync(); await signIn.SignInAsync(account, false);
            return Results.Json(new { message = "Account created.", id = account.Id }, statusCode: 201);
        }).RequireRateLimiting("auth");
        app.MapPost("/api/auth/login", async (LoginInput input, SignInManager<Account> signIn) =>
        {
            if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrEmpty(input.Password) || input.Password.Length > 128) return Error("Enter your email and password.");
            var result = await signIn.PasswordSignInAsync(input.Email.Trim(), input.Password, false, true);
            return result.Succeeded ? Results.Ok(new { message = "Signed in." }) : Error(result.IsLockedOut ? "Too many attempts. Try again in ten minutes." : "The email or password is incorrect.", 401);
        }).RequireRateLimiting("auth");
        app.MapPost("/api/auth/logout", async (SignInManager<Account> signIn) => { await signIn.SignOutAsync(); return Results.Ok(new { message = "Signed out." }); }).RequireAuthorization();
        app.MapGet("/api/data", async (AppDb db, HttpContext c) =>
        {
            var files = await db.Files.AsNoTracking().ToDictionaryAsync(x => x.Id);
            var resources = await db.Resources.AsNoTracking().Where(r => r.Status == "Published").OrderByDescending(r => r.UpdatedAt).ToListAsync();
            var topics = await PublicTopics(db).AsNoTracking().Include(t => t.Replies).OrderByDescending(t => t.CreatedAt).ToListAsync();
            var uid = U(c);
            var follows = uid is not null ? (await db.Follows.Where(f => f.AccountId == uid).Select(f => f.TopicId).ToListAsync()).ToHashSet() : [];
            var endorsements = await db.ResourceEndorsements.AsNoTracking().GroupBy(x => x.ResourceId).ToDictionaryAsync(g => g.Key, g => g.Count());
            var myEndorsements = uid is not null ? (await db.ResourceEndorsements.AsNoTracking().Where(x => x.AccountId == uid).Select(x => x.ResourceId).ToListAsync()).ToHashSet() : [];
            var discussionCounts = topics.Where(t => t.ResourceId is not null).GroupBy(t => t.ResourceId!).ToDictionary(g => g.Key, g => g.Count());
            var votes = await db.TopicVotes.AsNoTracking().GroupBy(x => x.TopicId).ToDictionaryAsync(g => g.Key, g => g.Count());
            var myVotes = uid is not null ? (await db.TopicVotes.AsNoTracking().Where(x => x.AccountId == uid).Select(x => x.TopicId).ToListAsync()).ToHashSet() : [];
            return Results.Ok(new { profiles = await db.Profiles.AsNoTracking().ToListAsync(), resources = resources.Select(r => ResourceView(r, files, c, false, endorsements, myEndorsements, discussionCounts)), topics = topics.Select(t => TopicView(t, c, follows, votes, myVotes)) });
        });
        app.MapGet("/api/educators/{id}", async (string id, AppDb db) => await db.Profiles.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id) is { } profile ? Results.Ok(profile) : Error("Educator not found.", 404));
        app.MapPut("/api/profile", async (ProfileInput input, AppDb db, HttpContext c) =>
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.School) || !Regions.Contains(input.Region) || !Length(input.Name, 140) || !Length(input.School, 140) || !Length(input.Subject, 140) || !Length(input.Bio, 500)) return Error("Provide your name, school, and region, and keep fields within their limits.");
            var p = await Me(db, c); p.Name = Text(input.Name); p.School = Text(input.School); p.Region = input.Region!; p.Subject = Text(input.Subject); p.Bio = Text(input.Bio);
            await using var tx = await db.Database.BeginTransactionAsync();
            await db.Resources.Where(x => x.OwnerId == U(c)).ExecuteUpdateAsync(x => x.SetProperty(r => r.Author, p.Name));
            await db.Topics.Where(x => x.OwnerId == U(c)).ExecuteUpdateAsync(x => x.SetProperty(r => r.Author, p.Name));
            await db.Replies.Where(x => x.OwnerId == U(c)).ExecuteUpdateAsync(x => x.SetProperty(r => r.Author, p.Name));
            await db.SaveChangesAsync(); await tx.CommitAsync(); return Results.Ok(p);
        }).RequireAuthorization();
        MapResources(app); MapCollaboration(app); MapAccountFeatures(app);
    }
    static void MapResources(WebApplication app)
    {
        app.MapGet("/api/resources", async (HttpRequest request, AppDb db, HttpContext c) =>
        {
            var files = await db.Files.AsNoTracking().ToDictionaryAsync(x => x.Id);
            var list = await db.Resources.AsNoTracking().Where(r => r.Status == "Published").ToListAsync();
            var uid = U(c);
            var endorsements = await db.ResourceEndorsements.AsNoTracking().GroupBy(x => x.ResourceId).ToDictionaryAsync(g => g.Key, g => g.Count());
            var myEndorsements = uid is not null ? (await db.ResourceEndorsements.AsNoTracking().Where(x => x.AccountId == uid).Select(x => x.ResourceId).ToListAsync()).ToHashSet() : [];
            var discussionCounts = await PublicTopics(db).AsNoTracking().Where(t => t.ResourceId != null).GroupBy(t => t.ResourceId!).ToDictionaryAsync(g => g.Key, g => g.Count());
            string Q(string key) => request.Query[key].ToString().Trim();
            bool Matches(string actual, string key) => Q(key) == "" || actual.Equals(Q(key), StringComparison.OrdinalIgnoreCase);
            var q = Q("q");
            var filtered = list.Where(r => (q == "" || string.Join(" ", r.Title, r.Summary, r.Author, r.Subject, r.Region).Contains(q, StringComparison.OrdinalIgnoreCase)) && Matches(r.Subject, "subject") && Matches(r.Region, "region") && Matches(r.Type, "type") && Matches(r.GradeLevel, "grade") && Matches(r.Language, "language") && Matches(r.FileId is not null ? files.GetValueOrDefault(r.FileId)?.Format ?? "Summary" : "Summary", "format") && (Q("requirement") == "" || Text(r.Requirements).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Contains(Q("requirement"))));
            var results = (Q("sort").ToLowerInvariant() switch
            {
                "endorsed" => filtered.OrderByDescending(r => endorsements.GetValueOrDefault(r.Id)).ThenByDescending(r => r.DownloadCount),
                "downloads" => filtered.OrderByDescending(r => r.DownloadCount).ThenByDescending(r => endorsements.GetValueOrDefault(r.Id)),
                "discussed" => filtered.OrderByDescending(r => discussionCounts.GetValueOrDefault(r.Id)).ThenByDescending(r => r.UpdatedAt),
                _ => filtered.OrderByDescending(r => r.UpdatedAt)
            }).ToList();
            return Results.Ok(new { total = list.Count, count = results.Count, resources = results.Select(r => ResourceView(r, files, c, false, endorsements, myEndorsements, discussionCounts)) });
        });
        app.MapGet("/api/resources/{id}", async (string id, bool? preview, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (r is null || !CanRead(r, c)) return Error("Resource not found or no longer published.", 404);
            var files = await db.Files.AsNoTracking().ToDictionaryAsync(x => x.Id);
            var uid = U(c);
            var count = await db.ResourceEndorsements.CountAsync(x => x.ResourceId == id);
            var endorsed = uid is not null && await db.ResourceEndorsements.AnyAsync(x => x.ResourceId == id && x.AccountId == uid);
            var discCount = await PublicTopics(db).CountAsync(t => t.ResourceId == id);
            return Results.Ok(ResourceView(r, files, c, preview == true, new() { [id] = count }, endorsed ? [id] : [], new() { [id] = discCount }));
        });
        app.MapPost("/api/resources/{id}/endorse", async (string id, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.Status == "Published");
            if (r is null) return Error("Resource not found.", 404);
            var uid = U(c)!;
            if (!await db.ResourceEndorsements.AnyAsync(x => x.ResourceId == id && x.AccountId == uid))
            {
                db.ResourceEndorsements.Add(new ResourceEndorsement { ResourceId = id, AccountId = uid });
                var me = await Me(db, c);
                await Notify(db, [r.OwnerId], uid, $"{me.Name} found your resource useful in class: {r.Title}", $"/resources/{id}");
                await db.SaveChangesAsync();
            }
            var count = await db.ResourceEndorsements.CountAsync(x => x.ResourceId == id);
            return Results.Ok(new { endorsed = true, endorsementCount = count });
        }).RequireAuthorization();
        app.MapDelete("/api/resources/{id}/endorse", async (string id, AppDb db, HttpContext c) =>
        {
            await db.ResourceEndorsements.Where(x => x.ResourceId == id && x.AccountId == U(c)).ExecuteDeleteAsync();
            var count = await db.ResourceEndorsements.CountAsync(x => x.ResourceId == id);
            return Results.Ok(new { endorsed = false, endorsementCount = count });
        }).RequireAuthorization();
        app.MapGet("/api/me/resources", async (AppDb db, HttpContext c) =>
        {
            var files = await db.Files.AsNoTracking().ToDictionaryAsync(x => x.Id);
            var items = await db.Resources.AsNoTracking().Where(r => r.OwnerId == U(c)).OrderByDescending(r => r.UpdatedAt).ToListAsync();
            return Results.Ok(items.Select(r => ResourceView(r, files, c, true)));
        }).RequireAuthorization();
        app.MapPost("/api/resources", async (ResourceInput input, AppDb db, HttpContext c) =>
        {
            var w = Normalize(input); var errors = ResourceErrors(w, false); if (errors.Count > 0) return Error("Check the highlighted fields.", fields: errors);
            if (w.FileId is not null && !await db.Files.AnyAsync(f => f.Id == w.FileId && f.OwnerId == U(c))) return Error("Choose a file uploaded by your account.", fields: new { fileId = "This attachment is not yours." });
            var r = new Resource { OwnerId = U(c), Author = (await Me(db, c)).Name }; Apply(r, w); db.Resources.Add(r); await db.SaveChangesAsync();
            return Results.Json(new { r.Id, r.Revision, r.Status, url = $"/resources/{r.Id}" }, statusCode: 201);
        }).RequireAuthorization();
        app.MapPut("/api/resources/{id}", async (string id, ResourceInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.FindAsync(id); if (r is null) return Error("Resource not found.", 404); if (!Owner(r.OwnerId, c)) return Error("Only the author can edit this resource.", 403);
            if (r.Status == "Archived") return Error("Restore the resource before editing.", 409);
            if (r.Revision != input.Revision) return Error("This resource changed. Reload before saving.", 409);
            var w = Normalize(input); var errors = ResourceErrors(w, false); if (errors.Count > 0) return Error("Check the highlighted fields.", fields: errors);
            if (w.FileId is not null && !await db.Files.AnyAsync(f => f.Id == w.FileId && f.OwnerId == U(c))) return Error("Choose a file uploaded by your account.", 403);
            if (r.Status == "Published") r.PendingJson = JsonSerializer.Serialize(w); else Apply(r, w);
            r.Revision++; await db.SaveChangesAsync(); return Results.Ok(new { r.Id, r.Revision, r.Status, hasDraft = r.PendingJson is not null });
        }).RequireAuthorization();
        app.MapPost("/api/resources/{id}/publish", async (string id, RevisionInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.FindAsync(id); if (r is null) return Error("Resource not found.", 404); if (!Owner(r.OwnerId, c)) return Error("Only the author can publish.", 403);
            if (r.Revision != input.Revision || r.Status == "Archived") return Error("Reload the resource before publishing.", 409);
            if (r.Status == "Published" && r.PendingJson is null) return Error("There are no unpublished changes.", 409);
            var w = Normalize(Working(r)); var errors = ResourceErrors(w, true); if (errors.Count > 0) return Error("Complete the publication details first.", fields: errors);
            if (!await db.Files.AnyAsync(f => f.Id == w.FileId && f.OwnerId == U(c))) return Error("The attachment is unavailable.");
            var update = r.Status == "Published"; Apply(r, w); r.Status = "Published"; r.PendingJson = null; r.UpdatedAt = DateTimeOffset.UtcNow; r.Revision++;
            if (update)
            {
                var saved = await (from b in db.Bookmarks join col in db.Collections on b.CollectionId equals col.Id where b.ResourceId == id select col.OwnerId).ToListAsync();
                var followers = await (from f in db.Follows join t in db.Topics on f.TopicId equals t.Id where t.ResourceId == id select f.AccountId).ToListAsync();
                await Notify(db, saved.Concat(followers), U(c), $"A saved resource was updated: {r.Title}", $"/resources/{id}");
            }
            await db.SaveChangesAsync(); return Results.Ok(new { r.Id, r.Revision, r.Status });
        }).RequireAuthorization();
        app.MapPost("/api/resources/{id}/archive", async (string id, RevisionInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.FindAsync(id); if (r is null) return Error("Resource not found.", 404); if (!Owner(r.OwnerId, c)) return Error("Only the author can archive.", 403);
            if (r.Revision != input.Revision || r.Status == "Archived") return Error("Reload the resource first.", 409);
            r.Status = "Archived"; r.Revision++; await db.SaveChangesAsync(); return Results.Ok(new { r.Revision, r.Status });
        }).RequireAuthorization();
        app.MapPost("/api/resources/{id}/restore", async (string id, RevisionInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Resources.FindAsync(id); if (r is null) return Error("Resource not found.", 404); if (!Owner(r.OwnerId, c)) return Error("Only the author can restore.", 403);
            if (r.Status != "Archived" || r.Revision != input.Revision) return Error("Reload the resource first.", 409);
            if (r.PendingJson is not null) { Apply(r, Working(r)); r.PendingJson = null; } r.Status = "Draft"; r.Revision++; await db.SaveChangesAsync(); return Results.Ok(new { r.Revision, r.Status });
        }).RequireAuthorization();
        app.MapPost("/api/files", Upload).RequireAuthorization();
        app.MapGet("/api/resources/{id}/file", async (string id, bool? preview, bool? inline, AppDb db, HttpContext c, WorkspacePaths paths) =>
        {
            var r = await db.Resources.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id); if (r is null || !CanRead(r, c)) return Error("Resource not found.", 404);
            var fileId = preview == true && Owner(r.OwnerId, c) ? Working(r).FileId : r.FileId;
            var file = fileId is not null ? await db.Files.AsNoTracking().SingleOrDefaultAsync(x => x.Id == fileId) : null;
            if (file is null) return Error("No document is attached.", 404);
            var path = Path.Combine(paths.Files, file.StorageName); if (!File.Exists(path)) return Error("The document is unavailable. Contact the author.", 404);
            if (inline == true && file.Format == "PDF") return Results.File(path, "application/pdf", enableRangeProcessing: true);
            if (inline == true && file.Format == "TXT") return Results.File(path, "text/plain; charset=utf-8", enableRangeProcessing: true);
            if (preview != true && r.Status == "Published")
                await db.Resources.Where(x => x.Id == id).ExecuteUpdateAsync(x => x.SetProperty(p => p.DownloadCount, p => p.DownloadCount + 1));
            return Results.File(path, file.ContentType, file.OriginalName, enableRangeProcessing: true);
        }).RequireAuthorization();
    }
    static async Task<IResult> Upload(HttpRequest request, AppDb db, HttpContext c, WorkspacePaths paths)
    {
        if (!request.HasFormContentType) return Error("Choose a document to upload.");
        var form = await request.ReadFormAsync(); var file = form.Files.GetFile("file");
        if (file is null || file.Length == 0 || file.Length > 10 * 1024 * 1024) return Error("Choose a non-empty document of at most 10 MB.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!new[] { ".pdf", ".docx", ".txt" }.Contains(ext)) return Error("Only PDF, DOCX, and UTF-8 text files are supported.");
        var name = Path.GetFileName(file.FileName.Replace('\\', '/'));
        name = new string(name.Where(ch => !char.IsControl(ch)).ToArray());
        if (name.Length is 0 or > 180) return Error("Use a filename of at most 180 characters.");
        await using var memory = new MemoryStream(); await file.CopyToAsync(memory); var bytes = memory.ToArray();
        if (ext == ".pdf" && (!bytes.AsSpan().StartsWith("%PDF-"u8) || !Encoding.ASCII.GetString(bytes.AsSpan(Math.Max(0, bytes.Length - 1024))).Contains("%%EOF"))) return Error("The file is not a valid PDF document.");
        if (ext == ".txt")
        {
            if (bytes.Length > 1024 * 1024 || bytes.Contains((byte)0)) return Error("Text files must be UTF-8 and at most 1 MB.");
            try { _ = new UTF8Encoding(false, true).GetString(bytes); } catch (DecoderFallbackException) { return Error("The text document must use UTF-8 encoding."); }
        }
        if (ext == ".docx")
        {
            try
            {
                memory.Position = 0; using var zip = new ZipArchive(memory, ZipArchiveMode.Read, true);
                if (zip.Entries.Count > 500 || zip.Entries.Sum(x => x.Length) > 30 * 1024 * 1024 || zip.GetEntry("[Content_Types].xml") is null || zip.GetEntry("word/document.xml") is null || zip.Entries.Any(x => x.FullName.Contains("vbaProject", StringComparison.OrdinalIgnoreCase) || x.FullName.Contains(".."))) return Error("The DOCX structure is unsupported or exceeds the expanded-size limit.");
                foreach (var entryName in new[] { "[Content_Types].xml", "word/document.xml" })
                {
                    using var stream = zip.GetEntry(entryName)!.Open();
                    using var reader = System.Xml.XmlReader.Create(stream, new System.Xml.XmlReaderSettings { DtdProcessing = System.Xml.DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 30 * 1024 * 1024 });
                    var document = System.Xml.Linq.XDocument.Load(reader);
                    var expected = entryName == "word/document.xml" ? System.Xml.Linq.XName.Get("document", "http://schemas.openxmlformats.org/wordprocessingml/2006/main") : System.Xml.Linq.XName.Get("Types", "http://schemas.openxmlformats.org/package/2006/content-types");
                    if (document.Root?.Name != expected) return Error("The DOCX document structure is invalid.");
                }
            }
            catch (InvalidDataException) { return Error("The file is not a DOCX document."); }
            catch (System.Xml.XmlException) { return Error("The DOCX document XML is invalid."); }
        }
        var asset = new FileAsset { OwnerId = U(c)!, OriginalName = name, StorageName = Guid.NewGuid().ToString("N") + ext, Format = ext[1..].ToUpperInvariant(), Size = bytes.Length, ContentType = ext == ".pdf" ? "application/pdf" : ext == ".docx" ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document" : "text/plain; charset=utf-8" };
        var path = Path.Combine(paths.Files, asset.StorageName);
        await File.WriteAllBytesAsync(path, bytes);
        try { db.Files.Add(asset); await db.SaveChangesAsync(); } catch { File.Delete(path); throw; }
        return Results.Json(FileView(asset), statusCode: 201);
    }
}
