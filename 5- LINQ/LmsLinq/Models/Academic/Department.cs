namespace LmsLinq.Models;

public sealed class Department
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public bool IsDeleted { get; set; }

    // Navigations
    public List<AcademicProgram> Programs { get; set; } = [];
    public List<Course> Courses { get; set; } = [];
    public List<InstructorProfile> Instructors { get; set; } = [];

    public override string ToString() => $"{Code} — {Name} (Id={Id})";
}
