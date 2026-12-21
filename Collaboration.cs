using Microsoft.EntityFrameworkCore;
namespace StarLink;
public static partial class Api
{
    static string Tags(string? text) => string.Join(", ", Text(text).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(t => t.ToLowerInvariant()).Distinct());
    static bool ValidTopic(TopicInput input) => !string.IsNullOrWhiteSpace(input.Title) && Length(input.Title, 140) && !string.IsNullOrWhiteSpace(input.Body) && Length(input.Body, 4000) && Regions.Contains(input.Region) && Length(input.Tags, 200) && Tags(input.Tags).Split(',', StringSplitOptions.RemoveEmptyEntries).Length <= 6 && Tags(input.Tags).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).All(t => t.Length <= 30);
    static void MapCollaboration(WebApplication app)
    {
        app.MapGet("/api/topics/{id}", async (string id, AppDb db, HttpContext c) =>
        {
            var t = await PublicTopics(db).AsNoTracking().Include(x => x.Replies).SingleOrDefaultAsync(x => x.Id == id);
            if (t is null) return Error("Discussion not found or no longer available.", 404);
            var uid = U(c);
            var follows = uid is not null ? (await db.Follows.Where(f => f.AccountId == uid).Select(f => f.TopicId).ToListAsync()).ToHashSet() : [];
            var voteCount = await db.TopicVotes.CountAsync(v => v.TopicId == id);
            var voted = uid is not null && await db.TopicVotes.AnyAsync(v => v.TopicId == id && v.AccountId == uid);
            return Results.Ok(TopicView(t, c, follows, new() { [id] = voteCount }, voted ? [id] : []));
        });
        app.MapPost("/api/topics/{id}/upvote", async (string id, AppDb db, HttpContext c) =>
        {
            if (!await PublicTopics(db).AnyAsync(t => t.Id == id)) return Error("Discussion not found.", 404);
            var uid = U(c)!;
            if (!await db.TopicVotes.AnyAsync(v => v.TopicId == id && v.AccountId == uid))
            {
                db.TopicVotes.Add(new TopicVote { TopicId = id, AccountId = uid });
                await db.SaveChangesAsync();
            }
            var count = await db.TopicVotes.CountAsync(v => v.TopicId == id);
            return Results.Ok(new { voted = true, voteCount = count });
        }).RequireAuthorization();
        app.MapDelete("/api/topics/{id}/upvote", async (string id, AppDb db, HttpContext c) =>
        {
            await db.TopicVotes.Where(v => v.TopicId == id && v.AccountId == U(c)).ExecuteDeleteAsync();
            var count = await db.TopicVotes.CountAsync(v => v.TopicId == id);
            return Results.Ok(new { voted = false, voteCount = count });
        }).RequireAuthorization();
        app.MapPost("/api/topics", async (TopicInput input, AppDb db, HttpContext c) =>
        {
            if (!ValidTopic(input)) return Error("Add a title (140 characters), message (4,000 characters), region, and up to six tags of 30 characters.");
            var resourceId = string.IsNullOrWhiteSpace(input.ResourceId) ? null : input.ResourceId;
            var resource = resourceId is null ? null : await db.Resources.SingleOrDefaultAsync(r => r.Id == resourceId && r.Status == "Published");
            if (resourceId is not null && resource is null) return Error("The linked resource is not published.");
            var p = await Me(db, c);
            var t = new Topic { OwnerId = U(c), ResourceId = resourceId, Title = Text(input.Title), Body = Text(input.Body), Region = input.Region!, Author = p.Name, Tags = Tags(input.Tags) };
            db.Topics.Add(t); db.Follows.Add(new Follow { AccountId = U(c)!, TopicId = t.Id });
            if (resource is not null) await Notify(db, [resource.OwnerId], U(c), $"A question was posted on your resource: {resource.Title}", $"/discussions/{t.Id}");
            await db.SaveChangesAsync(); return Results.Json(new { t.Id, t.Revision, url = $"/discussions/{t.Id}" }, statusCode: 201);
        }).RequireAuthorization();
        app.MapPut("/api/topics/{id}", async (string id, TopicInput input, AppDb db, HttpContext c) =>
        {
            var t = await db.Topics.FindAsync(id); if (t is null) return Error("Discussion not found.", 404); if (!Owner(t.OwnerId, c)) return Error("Only the author can edit this discussion.", 403);
            if (t.IsHidden) return Error("This discussion is hidden by moderation.", 409);
            if (t.Revision != input.Revision) return Error("Reload the discussion before editing.", 409);
            if (!ValidTopic(input)) return Error("Check the title, message, region, and tags.");
            if (Text(input.ResourceId) != Text(t.ResourceId)) return Error("A discussion's resource link cannot be changed.");
            t.Title = Text(input.Title); t.Body = Text(input.Body); t.Region = input.Region!; t.Tags = Tags(input.Tags); t.UpdatedAt = DateTimeOffset.UtcNow; t.Revision++;
            await db.SaveChangesAsync(); return Results.Ok(new { t.Id, t.Revision });
        }).RequireAuthorization();
        app.MapPost("/api/topics/{id}/replies", async (string id, ReplyInput input, AppDb db, HttpContext c) =>
        {
            if (string.IsNullOrWhiteSpace(input.Body) || !Length(input.Body, 2000)) return Error("Write a reply of up to 2,000 characters.");
            var t = await PublicTopics(db).SingleOrDefaultAsync(t => t.Id == id); if (t is null) return Error("Discussion not found.", 404);
            var r = new Reply { TopicId = id, OwnerId = U(c), Author = (await Me(db, c)).Name, Body = Text(input.Body) }; db.Replies.Add(r);
            var followers = await db.Follows.Where(f => f.TopicId == id).Select(f => f.AccountId).ToListAsync();
            await Notify(db, followers.Concat([t.OwnerId]), U(c), $"{r.Author} replied to: {t.Title}", $"/discussions/{id}");
            await db.SaveChangesAsync(); return Results.Json(new { r.Id, r.Revision }, statusCode: 201);
        }).RequireAuthorization();
        app.MapPut("/api/replies/{id}", async (string id, ReplyInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Replies.FindAsync(id); if (r is null) return Error("Reply not found.", 404); if (!Owner(r.OwnerId, c)) return Error("Only the reply author can edit it.", 403);
            if (r.IsHidden || !await PublicTopics(db).AnyAsync(t => t.Id == r.TopicId)) return Error("This reply is unavailable.", 409);
            if (input.Revision != r.Revision) return Error("Reload the discussion before editing.", 409);
            if (string.IsNullOrWhiteSpace(input.Body) || !Length(input.Body, 2000)) return Error("Write a reply of up to 2,000 characters.");
            r.Body = Text(input.Body); r.UpdatedAt = DateTimeOffset.UtcNow; r.Revision++; await db.SaveChangesAsync(); return Results.Ok(new { r.Id, r.Revision });
        }).RequireAuthorization();
        app.MapPost("/api/topics/{id}/follow", async (string id, AppDb db, HttpContext c) =>
        {
            if (!await PublicTopics(db).AnyAsync(t => t.Id == id)) return Error("Discussion not found.", 404);
            if (!await db.Follows.AnyAsync(f => f.AccountId == U(c) && f.TopicId == id)) { db.Follows.Add(new Follow { AccountId = U(c)!, TopicId = id }); await db.SaveChangesAsync(); }
            return Results.Ok(new { following = true });
        }).RequireAuthorization();
        app.MapDelete("/api/topics/{id}/follow", async (string id, AppDb db, HttpContext c) =>
        {
            await db.Follows.Where(f => f.AccountId == U(c) && f.TopicId == id).ExecuteDeleteAsync(); return Results.Ok(new { following = false });
        }).RequireAuthorization();
        app.MapPost("/api/topics/{id}/helpful", async (string id, HelpfulInput input, AppDb db, HttpContext c) =>
        {
            var t = await PublicTopics(db).Include(t => t.Replies).SingleOrDefaultAsync(t => t.Id == id); if (t is null) return Error("Discussion not found.", 404);
            if (!Owner(t.OwnerId, c)) return Error("Only the question author can mark a helpful answer.", 403);
            if (t.Revision != input.Revision) return Error("Reload the discussion first.", 409);
            if (input.ReplyId is not null && !t.Replies.Any(r => r.Id == input.ReplyId && !r.IsHidden)) return Error("Choose a visible reply from this discussion.");
            t.HelpfulReplyId = input.ReplyId; t.Revision++;
            if (input.ReplyId is not null) await Notify(db, [t.Replies.First(r => r.Id == input.ReplyId).OwnerId], U(c), $"Your reply was marked helpful: {t.Title}", $"/discussions/{id}");
            await db.SaveChangesAsync(); return Results.Ok(new { t.Revision, t.HelpfulReplyId });
        }).RequireAuthorization();
        app.MapPost("/api/reports", async (ReportInput input, AppDb db, HttpContext c) =>
        {
            if (!new[] { "topic", "reply" }.Contains(input.TargetType) || !new[] { "Harassment", "Personal information", "Spam", "Other" }.Contains(input.Reason) || !Length(input.Detail, 1000)) return Error("Choose a valid content type, reason, and details of at most 1,000 characters.");
            var targetTopic = input.TargetType == "topic" ? input.TargetId : (await db.Replies.SingleOrDefaultAsync(r => r.Id == input.TargetId && !r.IsHidden))?.TopicId;
            if (targetTopic is null || !await PublicTopics(db).AnyAsync(t => t.Id == targetTopic)) return Error("The content is unavailable.", 404);
            if (await db.Reports.AnyAsync(r => r.ReporterId == U(c) && r.TargetType == input.TargetType && r.TargetId == input.TargetId && r.Status == "Open")) return Error("You already have a pending report for this content.", 409);
            var report = new ContentReport { ReporterId = U(c)!, TargetType = input.TargetType, TargetId = input.TargetId, Reason = input.Reason, Detail = Text(input.Detail) };
            db.Reports.Add(report); await db.SaveChangesAsync(); return Results.Json(new { report.Id, report.Status }, statusCode: 201);
        }).RequireAuthorization();
        app.MapGet("/api/admin/reports", async (AppDb db) =>
        {
            var reports = await db.Reports.AsNoTracking().OrderByDescending(r => r.CreatedAt).ToListAsync();
            var topics = await db.Topics.AsNoTracking().ToDictionaryAsync(t => t.Id); var replies = await db.Replies.AsNoTracking().ToDictionaryAsync(r => r.Id);
            var profiles = await db.Profiles.AsNoTracking().Where(p => p.AccountId != null).ToDictionaryAsync(p => p.AccountId!);
            return Results.Ok(reports.Select(r => new { report = r, reporter = profiles.GetValueOrDefault(r.ReporterId)?.Name ?? "Educator", resolvedBy = r.ResolvedById is not null ? profiles.GetValueOrDefault(r.ResolvedById)?.Name : null, title = r.TargetType == "topic" ? topics.GetValueOrDefault(r.TargetId)?.Title : "Reported reply", body = r.TargetType == "topic" ? topics.GetValueOrDefault(r.TargetId)?.Body : replies.GetValueOrDefault(r.TargetId)?.Body, isHidden = r.TargetType == "topic" ? topics.GetValueOrDefault(r.TargetId)?.IsHidden : replies.GetValueOrDefault(r.TargetId)?.IsHidden, topicId = r.TargetType == "topic" ? r.TargetId : replies.GetValueOrDefault(r.TargetId)?.TopicId }));
        }).RequireAuthorization(p => p.RequireRole("Admin"));
        app.MapPost("/api/admin/reports/{id}/resolve", async (string id, DecisionInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Reports.FindAsync(id); if (r is null) return Error("Report not found.", 404);
            if (r.Status != "Open" || r.Revision != input.Revision) return Error("This report has already changed. Reload the queue.", 409);
            if (!new[] { "Dismiss", "Hide" }.Contains(input.Decision) || Text(input.Note).Length is < 5 or > 1000) return Error("Choose a decision and provide a reason of 5-1,000 characters.");
            string? owner; string topicId;
            if (r.TargetType == "topic") { var t = await db.Topics.FindAsync(r.TargetId); if (t is null) return Error("Content no longer exists.", 404); owner = t.OwnerId; topicId = t.Id; if (input.Decision == "Hide") { t.IsHidden = true; t.Revision++; } }
            else { var reply = await db.Replies.FindAsync(r.TargetId); if (reply is null) return Error("Content no longer exists.", 404); owner = reply.OwnerId; topicId = reply.TopicId; if (input.Decision == "Hide") { reply.IsHidden = true; reply.Revision++; } }
            r.Status = "Resolved"; r.Decision = input.Decision; r.DecisionNote = Text(input.Note); r.ResolvedById = U(c); r.ResolvedAt = DateTimeOffset.UtcNow; r.Revision++;
            db.ModerationActions.Add(new ModerationAction { ActorId = U(c)!, ReportId = id, Action = input.Decision, Note = Text(input.Note) });
            await Notify(db, [r.ReporterId, owner], U(c), $"Moderation decision: {input.Decision}. {Text(input.Note)}", "/staffroom#notifications");
            await db.SaveChangesAsync(); return Results.Ok(new { r.Status, r.Revision });
        }).RequireAuthorization(p => p.RequireRole("Admin"));
        app.MapPost("/api/admin/reports/{id}/restore", async (string id, DecisionInput input, AppDb db, HttpContext c) =>
        {
            var r = await db.Reports.FindAsync(id); if (r is null) return Error("Report not found.", 404);
            if (r.Status != "Resolved" || r.Decision != "Hide" || r.Revision != input.Revision || await db.ModerationActions.AnyAsync(a => a.ReportId == id && a.Action == "Restore")) return Error("This report cannot be restored again. Reload the queue.", 409);
            if (Text(input.Note).Length is < 5 or > 1000) return Error("Explain the restoration in 5-1,000 characters.");
            string? owner; string topicId;
            if (r.TargetType == "topic") { var t = await db.Topics.FindAsync(r.TargetId); if (t is null) return Error("Content not found.", 404); t.IsHidden = false; t.Revision++; owner = t.OwnerId; topicId = t.Id; }
            else { var reply = await db.Replies.FindAsync(r.TargetId); if (reply is null) return Error("Content not found.", 404); reply.IsHidden = false; reply.Revision++; owner = reply.OwnerId; topicId = reply.TopicId; }
            r.Revision++; r.Decision = "Restored"; r.DecisionNote = Text(input.Note); r.ResolvedAt = DateTimeOffset.UtcNow; r.ResolvedById = U(c);
            db.ModerationActions.Add(new ModerationAction { ActorId = U(c)!, ReportId = id, Action = "Restore", Note = Text(input.Note) });
            await Notify(db, [owner, r.ReporterId], U(c), $"Reported content was restored. {Text(input.Note)}", $"/discussions/{topicId}"); await db.SaveChangesAsync(); return Results.Ok(new { r.Revision, r.Decision });
        }).RequireAuthorization(p => p.RequireRole("Admin"));
        app.MapGet("/api/admin/moderation-log", async (AppDb db) => Results.Ok(await db.ModerationActions.AsNoTracking().OrderByDescending(a => a.CreatedAt).ToListAsync())).RequireAuthorization(p => p.RequireRole("Admin"));
    }
}
