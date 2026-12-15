namespace LmsLinq.Models;

public sealed class Course
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public decimal CreditHours { get; set; }
    public decimal PassingScore { get; set; } = 60;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }

    // Navigations
    public Department Department { get; set; } = null!;
    public List<ProgramCourse> ProgramCourses { get; set; } = [];
    public List<CoursePrerequisite> Prerequisites { get; set; } = [];
    public List<CoursePrerequisite> RequiredByCourses { get; set; } = [];
    public List<CourseModule> Modules { get; set; } = [];
    public List<Section> Sections { get; set; } = [];
    public List<Question> Questions { get; set; } = [];

    public override string ToString() => $"{Code} — {Title} (Id={Id})";
}
