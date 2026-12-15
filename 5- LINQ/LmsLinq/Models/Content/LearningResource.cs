namespace LmsLinq.Models;

public sealed class LearningResource
{
    public long Id { get; set; }
    public long LessonId { get; set; }
    public string Title { get; set; } = "";
    public string? ResourceUrl { get; set; }
    public string? StorageKey { get; set; }
    public short SortOrder { get; set; }
    public bool IsDownloadable { get; set; }
    public byte ResourceType { get; set; }

    // Navigations
    public Lesson Lesson { get; set; } = null!;
    public List<LearningResourceVersion> Versions { get; set; } = [];

    public override string ToString() => $"Resource {Id}: {Title}";
}
