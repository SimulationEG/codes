namespace LmsLinq.Models;

public sealed class SectionInstructor
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public long InstructorId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime AssignedAtUtc { get; set; }

    // Navigations
    public Section Section { get; set; } = null!;
    public InstructorProfile Instructor { get; set; } = null!;

    public override string ToString() => $"SectionInstructor Section={SectionId} Instructor={InstructorId}";
}
