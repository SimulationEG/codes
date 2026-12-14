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
}

