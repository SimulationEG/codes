namespace LmsLinq.Models;

public sealed class LearningResourceVersion
{
    public long Id { get; set; }
    public long LearningResourceId { get; set; }
    public int VersionNumber { get; set; }
    public string Title { get; set; } = "";
    public byte ResourceType { get; set; }
    public string? ResourceUrl { get; set; }
    public string? StorageKey { get; set; }
    public bool IsDownloadable { get; set; }
    public string? ChangeNote { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public long PublishedByUserId { get; set; }
    public bool IsCurrent { get; set; }

    // Navigations
    public LearningResource LearningResource { get; set; } = null!;
    public User PublishedByUser { get; set; } = null!;

    public override string ToString() => $"ResourceVersion {Id} ResourceId={LearningResourceId} v{VersionNumber}";
}
