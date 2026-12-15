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

    // Navigations
    public AttendanceSession AttendanceSession { get; set; } = null!;
    public Enrollment Enrollment { get; set; } = null!;
    public AttendanceStatus AttendanceStatus { get; set; } = null!;
    public User RecordedByUser { get; set; } = null!;

    public override string ToString() => $"Attendance Enrollment={EnrollmentId} StatusId={AttendanceStatusId} Late={MinutesLate}m";
}
