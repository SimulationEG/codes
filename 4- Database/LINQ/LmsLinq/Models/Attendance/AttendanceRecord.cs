namespace LmsLinq.Models;

public sealed class AttendanceRecord
{
    public long Id { get; set; }
    public long AttendanceSessionId { get; set; }
    public long EnrollmentId { get; set; }
    public byte AttendanceStatusId { get; set; }
    public short MinutesLate { get; set; }
    public string? Notes { get; set; }
    public long RecordedByUserId { get; set; }
    public DateTime RecordedAtUtc { get; set; }
}

