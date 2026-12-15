namespace LmsLinq.Models;

public sealed class Section
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public int TermId { get; set; }
    public string SectionCode { get; set; } = "";
    public short Capacity { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte DeliveryMode { get; set; }
    public byte Status { get; set; }

    // Navigations
    public Course Course { get; set; } = null!;
    public AcademicTerm Term { get; set; } = null!;
    public List<SectionInstructor> Instructors { get; set; } = [];
    public List<SectionMeetingSlot> MeetingSlots { get; set; } = [];
    public List<Enrollment> Enrollments { get; set; } = [];
    public List<Assessment> Assessments { get; set; } = [];
    public List<AttendanceSession> AttendanceSessions { get; set; } = [];
    public List<Announcement> Announcements { get; set; } = [];

    public override string ToString() => $"{SectionCode} CourseId={CourseId} Cap={Capacity} Status={Status}";
}
