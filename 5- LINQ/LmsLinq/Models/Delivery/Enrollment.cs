namespace LmsLinq.Models;

public sealed class Enrollment
{
    public long Id { get; set; }
    public long SectionId { get; set; }
    public long StudentId { get; set; }
    public byte EnrollmentStatusId { get; set; }
    public DateTime EnrolledAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public decimal? FinalScore { get; set; }
    public string? FinalGrade { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public long ProgramMembershipId { get; set; }
    public int? WaitlistPosition { get; set; }

    // Navigations
    public Section Section { get; set; } = null!;
    public StudentProfile Student { get; set; } = null!;
    public EnrollmentStatus EnrollmentStatus { get; set; } = null!;
    public ProgramMembership ProgramMembership { get; set; } = null!;
    public List<AssessmentAttempt> AssessmentAttempts { get; set; } = [];
    public List<AttendanceRecord> AttendanceRecords { get; set; } = [];
    public List<InvoiceItem> InvoiceItems { get; set; } = [];

    public override string ToString() => $"Enrollment {Id} Student={StudentId} Section={SectionId} Score={FinalScore} Grade={FinalGrade}";
}
