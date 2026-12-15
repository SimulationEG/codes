namespace LmsLinq.Models;

public sealed class EnrollmentStatus
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public bool IsFinal { get; set; }
    public short SortOrder { get; set; }
    public bool CountsTowardCapacity { get; set; }
    public bool AllowsAttendance { get; set; }

    // Navigations
    public List<Enrollment> Enrollments { get; set; } = [];

    public override string ToString() => $"{Code} — {Name}";
}
