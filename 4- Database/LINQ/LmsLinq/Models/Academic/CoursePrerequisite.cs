namespace LmsLinq.Models;

public sealed class CoursePrerequisite
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public int PrerequisiteCourseId { get; set; }
    public decimal MinimumGradePercent { get; set; } = 60;
}

