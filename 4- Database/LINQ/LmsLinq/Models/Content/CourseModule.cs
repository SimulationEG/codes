namespace LmsLinq.Models;

public sealed class CourseModule
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public short SortOrder { get; set; }
    public bool IsPublished { get; set; }
}

