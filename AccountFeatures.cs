using System.Text;
using Microsoft.EntityFrameworkCore;
namespace StarLink;
public static partial class Api
{
    static void MapAccountFeatures(WebApplication app)
    {
        app.MapGet("/api/collections", async (AppDb db, HttpContext c) =>
        {
            var collections = await db.Collections.AsNoTracking().Where(x => x.OwnerId == U(c)).OrderBy(x => x.CreatedAt).ToListAsync();
            var ids = collections.Select(x => x.Id).ToList();
            var items = await db.Bookmarks.AsNoTracking().Where(x => ids.Contains(x.CollectionId)).ToListAsync();
            var saved = items.Select(x => x.ResourceId).ToList(); var files = await db.Files.AsNoTracking().ToDictionaryAsync(f => f.Id);
            var available = await db.Resources.AsNoTracking().Where(x => saved.Contains(x.Id) && x.Status == "Published").ToListAsync();
            return Results.Ok(new { collections = collections.Select(x => new { x.Id, x.Name, resourceIds = items.Where(b => b.CollectionId == x.Id).Select(b => b.ResourceId) }), resources = available.Select(r => ResourceView(r, files, c)), unavailableCount = saved.Distinct().Count() - available.Count });
        }).RequireAuthorization();
        app.MapPost("/api/collections", async (NameInput input, AppDb db, HttpContext c) =>
        {
            var name = Text(input.Name); if (name.Length is < 1 or > 80) return Error("Use a collection name of 1-80 characters.");
            if (await db.Collections.CountAsync(x => x.OwnerId == U(c)) >= 30) return Error("You can create up to 30 collections.");
            var col = new Collection { OwnerId = U(c)!, Name = name }; db.Collections.Add(col); await db.SaveChangesAsync(); return Results.Json(new { col.Id, col.Name }, statusCode: 201);
        }).RequireAuthorization();
        app.MapPut("/api/collections/{id}", async (string id, NameInput input, AppDb db, HttpContext c) =>
        {
            var col = await db.Collections.FindAsync(id); if (col is null) return Error("Collection not found.", 404); if (!Owner(col.OwnerId, c)) return Error("This collection belongs to another account.", 403);
            var name = Text(input.Name); if (name.Length is < 1 or > 80) return Error("Use a collection name of 1-80 characters."); col.Name = name; await db.SaveChangesAsync(); return Results.Ok(new { col.Id, col.Name });
        }).RequireAuthorization();
        app.MapPut("/api/collections/{id}/resources/{resourceId}", async (string id, string resourceId, AppDb db, HttpContext c) =>
        {
            var col = await db.Collections.FindAsync(id); if (col is null) return Error("Collection not found.", 404); if (!Owner(col.OwnerId, c)) return Error("This collection belongs to another account.", 403);
            if (!await db.Resources.AnyAsync(r => r.Id == resourceId && r.Status == "Published")) return Error("Only published resources can be saved.", 404);
            if (!await db.Bookmarks.AnyAsync(b => b.CollectionId == id && b.ResourceId == resourceId)) { db.Bookmarks.Add(new Bookmark { CollectionId = id, ResourceId = resourceId }); await db.SaveChangesAsync(); }
            return Results.Ok(new { saved = true });
        }).RequireAuthorization();
        app.MapDelete("/api/collections/{id}/resources/{resourceId}", async (string id, string resourceId, AppDb db, HttpContext c) =>
        {
            var col = await db.Collections.FindAsync(id); if (col is null) return Error("Collection not found.", 404); if (!Owner(col.OwnerId, c)) return Error("This collection belongs to another account.", 403);
            await db.Bookmarks.Where(b => b.CollectionId == id && b.ResourceId == resourceId).ExecuteDeleteAsync(); return Results.Ok(new { saved = false });
        }).RequireAuthorization();
        app.MapGet("/api/notifications", async (AppDb db, HttpContext c) => Results.Ok(await db.Notifications.AsNoTracking().Where(n => n.AccountId == U(c)).OrderByDescending(n => n.CreatedAt).Take(200).ToListAsync())).RequireAuthorization();
        app.MapPost("/api/notifications/{id}/read", async (string id, AppDb db, HttpContext c) =>
        {
            var n = await db.Notifications.FindAsync(id); if (n is null) return Error("Notification not found.", 404); if (!Owner(n.AccountId, c)) return Error("This notification belongs to another account.", 403); n.IsRead = true; await db.SaveChangesAsync(); return Results.Ok(new { n.IsRead });
        }).RequireAuthorization();
        app.MapPost("/api/notifications/read-all", async (AppDb db, HttpContext c) => { await db.Notifications.Where(n => n.AccountId == U(c)).ExecuteUpdateAsync(x => x.SetProperty(n => n.IsRead, true)); return Results.Ok(new { message = "All notifications marked read." }); }).RequireAuthorization();
        app.MapGet("/api/me/reports", async (AppDb db, HttpContext c) => Results.Ok(await db.Reports.AsNoTracking().Where(r => r.ReporterId == U(c)).OrderByDescending(r => r.CreatedAt).ToListAsync())).RequireAuthorization();
        app.MapGet("/api/admin/summary", async (AppDb db) =>
        {
            var profiles = await db.Profiles.AsNoTracking().ToListAsync(); var resources = await db.Resources.AsNoTracking().Where(r => r.Status == "Published").ToListAsync(); var topics = await PublicTopics(db).AsNoTracking().Include(t => t.Replies).ToListAsync();
            return Results.Ok(new { educatorCount = profiles.Count, resourceCount = resources.Count, replyCount = topics.Sum(t => t.Replies.Count(r => !r.IsHidden)), regions = profiles.Select(p => p.Region).Distinct().Count(), byRegion = profiles.GroupBy(p => p.Region).ToDictionary(g => g.Key, g => g.Count()), subjectCounts = resources.GroupBy(r => r.Subject).ToDictionary(g => g.Key, g => g.Count()), topics = topics.Count, solvedTopics = topics.Count(t => t.HelpfulReplyId is not null), totalDownloads = resources.Sum(r => r.DownloadCount), totalEndorsements = await db.ResourceEndorsements.CountAsync(), totalVotes = await db.TopicVotes.CountAsync(), openReports = await db.Reports.CountAsync(r => r.Status == "Open"), accounts = await db.Users.CountAsync(), sampleProfiles = profiles.Count(p => p.IsSample) });
        }).RequireAuthorization(p => p.RequireRole("Admin"));
        app.MapGet("/api/admin/report", async (AppDb db) =>
        {
            await using var snapshot = await db.Database.BeginTransactionAsync();
            var profiles = await db.Profiles.AsNoTracking().ToListAsync(); var resources = await db.Resources.AsNoTracking().Where(r => r.Status == "Published").ToListAsync(); var topics = await PublicTopics(db).AsNoTracking().Include(t => t.Replies).ToListAsync();
            static string Csv(string v) => "\"" + (v.TrimStart().Length > 0 && "=+-@".Contains(v.TrimStart()[0]) ? "'" : "") + v.Replace("\"", "\"\"") + "\"";
            var lines = new List<string> { "GuroUP workspace report", $"Generated UTC,{DateTimeOffset.UtcNow:O}", "Scope,Includes labeled sample records and registered educator accounts", "Reliability,Participation alone is insufficient evidence for educational-need recommendations", "Metric,Count", $"Educator profiles,{profiles.Count}", $"Published resources,{resources.Count}", $"Discussions,{topics.Count}", $"Replies,{topics.Sum(t => t.Replies.Count(r => !r.IsHidden))}", "", "Region,Educators,Resources,Discussions,Replies" };
            foreach (var region in profiles.Select(p => p.Region).Concat(resources.Select(r => r.Region)).Concat(topics.Select(t => t.Region)).Distinct().Order())
            {
                var ts = topics.Where(t => t.Region == region).ToList(); lines.Add($"{Csv(region)},{profiles.Count(p => p.Region == region)},{resources.Count(r => r.Region == region)},{ts.Count},{ts.Sum(t => t.Replies.Count(r => !r.IsHidden))}");
            }
            return Results.File(Encoding.UTF8.GetBytes("\uFEFF" + string.Join("\r\n", lines)), "text/csv; charset=utf-8", $"guroup-report-{DateTime.UtcNow:yyyyMMdd-HHmmss}.csv");
        }).RequireAuthorization(p => p.RequireRole("Admin"));
        app.MapPost("/api/admin/backup", async (AppDb db, WorkspacePaths paths) => { var path = await Bootstrap.Backup(db, paths); return Results.File(path, "application/zip", Path.GetFileName(path)); }).RequireAuthorization(p => p.RequireRole("Admin"));
    }
}
