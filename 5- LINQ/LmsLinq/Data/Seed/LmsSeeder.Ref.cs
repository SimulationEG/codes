using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedRef(LmsDb db)
    {
        db.AssessmentTypeList.AddRange(
        [
            new AssessmentType { Id = 1, Code = "QUIZ", Name = "Quiz", DefaultWeightPercent = 5, SortOrder = 1, DefaultMaximumAttempts = 2 },
            new AssessmentType { Id = 2, Code = "MIDTERM", Name = "Midterm Exam", DefaultWeightPercent = 25, SortOrder = 2, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 3, Code = "FINAL", Name = "Final Exam", DefaultWeightPercent = 40, SortOrder = 3, DefaultMaximumAttempts = 1, IsProctored = true },
            new AssessmentType { Id = 4, Code = "ASSIGNMENT", Name = "Assignment", DefaultWeightPercent = 15, SortOrder = 4, DefaultMaximumAttempts = 3 },
            new AssessmentType { Id = 5, Code = "PROJECT", Name = "Project", DefaultWeightPercent = 15, SortOrder = 5, DefaultMaximumAttempts = 1 },
            new AssessmentType { Id = 6, Code = "LAB", Name = "Lab Quiz", DefaultWeightPercent = 5, SortOrder = 6, DefaultMaximumAttempts = 2 },
            new AssessmentType { Id = 7, Code = "ORAL", Name = "Oral Exam", DefaultWeightPercent = 10, SortOrder = 7, DefaultMaximumAttempts = 1, IsProctored = true }
        ]);

        db.AttendanceStatusList.AddRange(
        [
            new AttendanceStatus { Id = 1, Code = "PRESENT", Name = "Present", CountsAsPresent = true, SortOrder = 1 },
            new AttendanceStatus { Id = 2, Code = "ABSENT", Name = "Absent", CountsAsPresent = false, SortOrder = 2, RequiresReason = true },
            new AttendanceStatus { Id = 3, Code = "LATE", Name = "Late", CountsAsPresent = true, SortOrder = 3 },
            new AttendanceStatus { Id = 4, Code = "EXCUSED", Name = "Excused Absence", CountsAsPresent = false, SortOrder = 4, RequiresReason = true },
            new AttendanceStatus { Id = 5, Code = "REMOTE", Name = "Remote Present", CountsAsPresent = true, SortOrder = 5 }
        ]);

        db.EnrollmentStatusList.AddRange(
        [
            new EnrollmentStatus { Id = 1, Code = "ENROLLED", Name = "Enrolled", SortOrder = 1, CountsTowardCapacity = true, AllowsAttendance = true },
            new EnrollmentStatus { Id = 2, Code = "COMPLETED", Name = "Completed", IsFinal = true, SortOrder = 2, AllowsAttendance = false },
            new EnrollmentStatus { Id = 3, Code = "DROPPED", Name = "Dropped", IsFinal = true, SortOrder = 3 },
            new EnrollmentStatus { Id = 4, Code = "WAITLIST", Name = "Waitlisted", SortOrder = 4 },
            new EnrollmentStatus { Id = 5, Code = "FAILED", Name = "Failed", IsFinal = true, SortOrder = 5 },
            new EnrollmentStatus { Id = 6, Code = "WITHDRAWN", Name = "Withdrawn", IsFinal = true, SortOrder = 6 }
        ]);

        db.PaymentMethodList.AddRange(
        [
            new PaymentMethod { Id = 1, Code = "CASH", Name = "Cash at cashier", SortOrder = 1 },
            new PaymentMethod { Id = 2, Code = "CARD", Name = "Visa/Mastercard", RequiresReference = true, SortOrder = 2, IsOnline = true },
            new PaymentMethod { Id = 3, Code = "BANK", Name = "Bank transfer (InstaPay/ACH)", RequiresReference = true, SortOrder = 3 },
            new PaymentMethod { Id = 4, Code = "WALLET", Name = "Mobile wallet (Vodafone Cash/Fawry)", RequiresReference = true, SortOrder = 4, IsOnline = true },
            new PaymentMethod { Id = 5, Code = "INSTALLMENT", Name = "Installment plan", RequiresReference = true, SortOrder = 5 }
        ]);
    }

    private static void SeedRoles(LmsDb db)
    {
        db.RoleList.AddRange(
        [
            new Role { Id = 1, Code = "admin", Name = "System Administrator", Description = "Full academic & finance access", IsSystem = true },
            new Role { Id = 2, Code = "instructor", Name = "Instructor", Description = "Teaches sections and grades assessments", IsSystem = true },
            new Role { Id = 3, Code = "student", Name = "Student", Description = "Enrolled learner", IsSystem = true },
            new Role { Id = 4, Code = "registrar", Name = "Registrar", Description = "Enrollment and records office", IsSystem = true },
            new Role { Id = 5, Code = "ta", Name = "Teaching Assistant", Description = "Supports labs and grading", IsSystem = true }
        ]);
    }
}
