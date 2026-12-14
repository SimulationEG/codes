namespace LmsLinq.Models;

public sealed class SectionInstructor
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public long InstructorId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime AssignedAtUtc { get; set; }
}

