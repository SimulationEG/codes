namespace LmsLinq.Models;

public sealed class LessonVersion
{
    public long Id { get; set; }
    public long LessonId { get; set; }
    public int VersionNumber { get; set; }
    public string Title { get; set; } = "";
    public string? ContentHtml { get; set; }
    public short? EstimatedMinutes { get; set; }
    public string? ChangeNote { get; set; }
    public DateTime PublishedAtUtc { get; set; }
    public long PublishedByUserId { get; set; }
    public bool IsCurrent { get; set; }

    // Navigations
    public Lesson Lesson { get; set; } = null!;
    public User PublishedByUser { get; set; } = null!;

    public override string ToString() => $"LessonVersion {Id} LessonId={LessonId} v{VersionNumber}";
}
