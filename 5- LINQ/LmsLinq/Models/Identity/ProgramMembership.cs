namespace LmsLinq.Models;

public sealed class ProgramMembership
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    public int ProgramId { get; set; }
    public DateTime JoinedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EndedAtUtc { get; set; }
    public bool IsDeleted { get; set; }

    // Navigations
    public StudentProfile Student { get; set; } = null!;
    public AcademicProgram Program { get; set; } = null!;
    public List<Enrollment> Enrollments { get; set; } = [];

    public override string ToString() => $"Membership Student={StudentId} Program={ProgramId} Active={IsActive}";
}
