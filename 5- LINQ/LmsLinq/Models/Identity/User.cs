namespace LmsLinq.Models;

public sealed class User
{
    public long Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public DateTime? LastLoginAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public byte Status { get; set; }
    public bool IsDeleted { get; set; }

    // Navigations
    public List<UserRole> UserRoles { get; set; } = [];
    public StudentProfile? StudentProfile { get; set; }
    public InstructorProfile? InstructorProfile { get; set; }
    public List<UserRole> RolesAssignedByMe { get; set; } = [];
    public List<AuditLog> AuditLogs { get; set; } = [];
    public List<Announcement> AnnouncementsCreated { get; set; } = [];
    public List<Assessment> AssessmentsCreated { get; set; } = [];
    public List<Question> QuestionsCreated { get; set; } = [];
    public List<AssessmentAttempt> AttemptsGraded { get; set; } = [];
    public List<AttendanceSession> AttendanceSessionsCreated { get; set; } = [];
    public List<AttendanceRecord> AttendanceRecordsRecorded { get; set; } = [];
    public List<Payment> PaymentsCreated { get; set; } = [];
    public List<LessonVersion> LessonVersionsPublished { get; set; } = [];
    public List<LearningResourceVersion> ResourceVersionsPublished { get; set; } = [];

    public override string ToString() => $"{FirstName} {LastName} <{Email}> (Id={Id})";
}
