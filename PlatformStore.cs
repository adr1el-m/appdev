using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace StarLink;

public sealed class Account : IdentityUser { public DateTime CreatedAt { get; set; } = DateTime.UtcNow; }
public sealed class Profile
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string? AccountId { get; set; }
    [MaxLength(140)] public string Name { get; set; } = "";
    public string Role { get; set; } = "Educator";
    [MaxLength(140)] public string School { get; set; } = "";
    [MaxLength(140)] public string Region { get; set; } = "";
    [MaxLength(140)] public string Subject { get; set; } = "";
    [MaxLength(500)] public string Bio { get; set; } = "";
    public bool IsSample { get; set; }
}
public sealed class Resource
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string? OwnerId { get; set; }
    public string Title { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Region { get; set; } = "";
    public string Type { get; set; } = "Teaching resource";
    public string Author { get; set; } = "";
    public string Summary { get; set; } = "";
    public string GradeLevel { get; set; } = "All grades";
    public string Language { get; set; } = "English";
    public string Requirements { get; set; } = "";
    public string License { get; set; } = "All rights reserved";
    public string Status { get; set; } = "Draft";
    public string? FileId { get; set; }
    public string? PendingJson { get; set; }
    public bool IsSample { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int Revision { get; set; } = 1;
    public int DownloadCount { get; set; }
}
public sealed class FileAsset
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string OwnerId { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public string StorageName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public string Format { get; set; } = "";
    public long Size { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public sealed class Topic
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string? OwnerId { get; set; }
    public string? ResourceId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string Region { get; set; } = "";
    public string Author { get; set; } = "";
    public string Tags { get; set; } = "";
    public bool IsHidden { get; set; }
    public string? HelpfulReplyId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int Revision { get; set; } = 1;
    public List<Reply> Replies { get; set; } = [];
}
public sealed class Reply
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string TopicId { get; set; } = "";
    public string? OwnerId { get; set; }
    public string Author { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IsHidden { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public int Revision { get; set; } = 1;
}
public sealed class Collection
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string OwnerId { get; set; } = "";
    public string Name { get; set; } = "Reading shelf";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public sealed class Bookmark { public string CollectionId { get; set; } = ""; public string ResourceId { get; set; } = ""; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Follow { public string AccountId { get; set; } = ""; public string TopicId { get; set; } = ""; }
public sealed class ResourceEndorsement { public string ResourceId { get; set; } = ""; public string AccountId { get; set; } = ""; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; }
public sealed class TopicVote { public string TopicId { get; set; } = ""; public string AccountId { get; set; } = ""; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Notification
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string AccountId { get; set; } = "";
    public string Message { get; set; } = "";
    public string Url { get; set; } = "/staffroom#home";
    public bool IsRead { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public sealed class ContentReport
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string ReporterId { get; set; } = "";
    public string TargetType { get; set; } = "";
    public string TargetId { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Status { get; set; } = "Open";
    public string? Decision { get; set; }
    public string? DecisionNote { get; set; }
    public string? ResolvedById { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ResolvedAt { get; set; }
    public int Revision { get; set; } = 1;
}
public sealed class ModerationAction
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string ActorId { get; set; } = "";
    public string ReportId { get; set; } = "";
    public string Action { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
public sealed class ImportRecord { public string Id { get; set; } = "legacy-json-v1"; public DateTime ImportedAt { get; set; } = DateTime.UtcNow; }
public sealed class PlatformData { public List<Profile> Profiles { get; set; } = []; public List<Resource> Resources { get; set; } = []; public List<Topic> Topics { get; set; } = []; }
public sealed record ResourceInput(string? Title, string? Subject, string? Region, string? Type, string? Summary, string? GradeLevel, string? Language, string? Requirements, string? License, string? FileId, int Revision = 0);
public sealed record ProfileInput(string? Name, string? School, string? Region, string? Subject, string? Bio);
public sealed record RegisterInput(string Email, string Password, string Name, string School, string Region);
public sealed record LoginInput(string Email, string Password);
public sealed record TopicInput(string? Title, string? Body, string? Region, string? Tags, string? ResourceId, int Revision = 0);
public sealed record ReplyInput(string? Body, int Revision = 0);
public sealed record RevisionInput(int Revision);
public sealed record HelpfulInput(string? ReplyId, int Revision);
public sealed record NameInput(string? Name);
public sealed record ReportInput(string TargetType, string TargetId, string Reason, string? Detail);
public sealed record DecisionInput(string Decision, string Note, int Revision);

public sealed class AppDb(DbContextOptions<AppDb> options) : IdentityDbContext<Account>(options)
{
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<FileAsset> Files => Set<FileAsset>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Reply> Replies => Set<Reply>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
    public DbSet<Follow> Follows => Set<Follow>();
    public DbSet<ResourceEndorsement> ResourceEndorsements => Set<ResourceEndorsement>();
    public DbSet<TopicVote> TopicVotes => Set<TopicVote>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ContentReport> Reports => Set<ContentReport>();
    public DbSet<ModerationAction> ModerationActions => Set<ModerationAction>();
    public DbSet<ImportRecord> Imports => Set<ImportRecord>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        var timestamp = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTimeOffset, long>(v => v.UtcDateTime.Ticks, v => new DateTimeOffset(v, TimeSpan.Zero));
        foreach (var entity in b.Model.GetEntityTypes())
            foreach (var property in entity.GetProperties())
                if (property.ClrType == typeof(DateTimeOffset) || property.ClrType == typeof(DateTimeOffset?)) property.SetValueConverter(timestamp);
        b.Entity<Profile>().HasIndex(x => x.AccountId).IsUnique();
        b.Entity<Profile>().HasOne<Account>().WithOne().HasForeignKey<Profile>(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Resource>().HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Resource>().HasOne<FileAsset>().WithMany().HasForeignKey(x => x.FileId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Resource>().Property(x => x.Revision).IsConcurrencyToken();
        b.Entity<Resource>().HasIndex(x => x.Status);
        b.Entity<FileAsset>().HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Topic>().HasMany(x => x.Replies).WithOne().HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Topic>().HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Topic>().HasOne<Resource>().WithMany().HasForeignKey(x => x.ResourceId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Topic>().Property(x => x.Revision).IsConcurrencyToken();
        b.Entity<Reply>().HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Reply>().Property(x => x.Revision).IsConcurrencyToken();
        b.Entity<Collection>().HasOne<Account>().WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Collection>().HasIndex(x => new { x.OwnerId, x.Name }).IsUnique();
        b.Entity<Bookmark>().HasKey(x => new { x.CollectionId, x.ResourceId });
        b.Entity<Bookmark>().HasOne<Collection>().WithMany().HasForeignKey(x => x.CollectionId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Bookmark>().HasOne<Resource>().WithMany().HasForeignKey(x => x.ResourceId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Follow>().HasKey(x => new { x.AccountId, x.TopicId });
        b.Entity<Follow>().HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Follow>().HasOne<Topic>().WithMany().HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ResourceEndorsement>().HasKey(x => new { x.ResourceId, x.AccountId });
        b.Entity<ResourceEndorsement>().HasOne<Resource>().WithMany().HasForeignKey(x => x.ResourceId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ResourceEndorsement>().HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TopicVote>().HasKey(x => new { x.TopicId, x.AccountId });
        b.Entity<TopicVote>().HasOne<Topic>().WithMany().HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TopicVote>().HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Notification>().HasOne<Account>().WithMany().HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Notification>().HasIndex(x => new { x.AccountId, x.IsRead });
        b.Entity<ContentReport>().HasOne<Account>().WithMany().HasForeignKey(x => x.ReporterId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ContentReport>().HasOne<Account>().WithMany().HasForeignKey(x => x.ResolvedById).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ContentReport>().HasIndex(x => new { x.ReporterId, x.TargetType, x.TargetId }).IsUnique().HasFilter("Status = 'Open'");
        b.Entity<ContentReport>().Property(x => x.Revision).IsConcurrencyToken();
        b.Entity<ModerationAction>().HasOne<Account>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ModerationAction>().HasOne<ContentReport>().WithMany().HasForeignKey(x => x.ReportId).OnDelete(DeleteBehavior.Restrict);
    }
}
