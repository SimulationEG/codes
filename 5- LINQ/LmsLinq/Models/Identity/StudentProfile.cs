namespace LmsLinq.Models;

public sealed class StudentProfile
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string StudentNumber { get; set; } = "";
    public DateOnly AdmissionDate { get; set; }
    public DateOnly? ExpectedGraduationDate { get; set; }
    public decimal? CurrentGpa { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public byte[] RowVersion { get; set; } = [];

    // Navigations
    public User User { get; set; } = null!;
    public List<ProgramMembership> Memberships { get; set; } = [];
    public List<Enrollment> Enrollments { get; set; } = [];
    public List<Invoice> Invoices { get; set; } = [];

    public override string ToString() => $"{StudentNumber} GPA={CurrentGpa} (UserId={UserId})";
}
