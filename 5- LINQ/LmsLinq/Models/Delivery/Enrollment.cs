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
}

