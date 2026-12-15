namespace LmsLinq.Models;

public sealed class AssessmentAttempt
{
    public long Id { get; set; }
    public long AssessmentId { get; set; }
    public long EnrollmentId { get; set; }
    public byte AttemptNumber { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? GradedAtUtc { get; set; }
    public decimal? Score { get; set; }
    public long? GradedByUserId { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; } = 1;

    // Navigations
    public Assessment Assessment { get; set; } = null!;
    public Enrollment Enrollment { get; set; } = null!;
    public User? GradedByUser { get; set; }
    public List<AttemptAnswer> Answers { get; set; } = [];

    public override string ToString() => $"Attempt #{AttemptNumber} AssessmentId={AssessmentId} Score={Score} Status={Status}";
}
