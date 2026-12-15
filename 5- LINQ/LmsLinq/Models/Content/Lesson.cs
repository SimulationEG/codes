namespace LmsLinq.Models;

public sealed class Lesson
{
    public long Id { get; set; }
    public long ModuleId { get; set; }
    public string Title { get; set; } = "";
    public string? ContentHtml { get; set; }
    public short? EstimatedMinutes { get; set; }
    public short SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAtUtc { get; set; }

    // Navigations
    public CourseModule Module { get; set; } = null!;
    public List<LessonVersion> Versions { get; set; } = [];
    public List<LearningResource> Resources { get; set; } = [];

    public override string ToString() => $"Lesson {SortOrder}: {Title} (ModuleId={ModuleId})";
}
