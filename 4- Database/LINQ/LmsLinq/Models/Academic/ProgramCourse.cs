namespace LmsLinq.Models;

public sealed class ProgramCourse
{
    public long Id { get; set; }
    public int ProgramId { get; set; }
    public int CourseId { get; set; }
    public byte? RecommendedTerm { get; set; }
    public bool IsRequired { get; set; } = true;
}

