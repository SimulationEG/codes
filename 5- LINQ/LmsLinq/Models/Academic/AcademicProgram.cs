namespace LmsLinq.Models;

public sealed class AcademicProgram
{
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public byte DurationTerms { get; set; }
    public decimal RequiredCredits { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }

    // Navigations
    public Department Department { get; set; } = null!;
    public List<ProgramCourse> ProgramCourses { get; set; } = [];
    public List<ProgramMembership> Memberships { get; set; } = [];

    public override string ToString() => $"{Code} — {Name} (Id={Id})";
}
