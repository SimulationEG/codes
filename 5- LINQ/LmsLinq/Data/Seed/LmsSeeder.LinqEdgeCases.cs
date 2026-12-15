using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// Extra rows / mutations so every common LINQ operator has interesting data
/// (nulls, empties, duplicates, soft-deletes, unmatched joins, in-progress attempts).
/// </summary>
public static partial class LmsSeeder
{
    private static void SeedLinqEdgeCases(LmsDb db, Random rng, DateTime now)
    {
        // --- nullables / soft-delete (Where / Any / All / DefaultIfEmpty) ---
        foreach (var s in db.StudentList.Take(40))
            s.CurrentGpa = null;

        foreach (var s in db.StudentList.Skip(40).Take(25))
            s.ExpectedGraduationDate = null;

        foreach (var u in db.UserList.Where(u => u.Email.Contains("@student.simulation.academy", StringComparison.Ordinal)).Take(15))
        {
            u.IsDeleted = true;
            u.PhoneNumber = null;
            u.LastLoginAtUtc = null;
        }

        foreach (var c in db.CourseList.Take(8))
            c.IsActive = false;

        foreach (var d in db.DepartmentList.Take(1))
            d.IsDeleted = true;

        foreach (var a in db.AssessmentsList.Where(a => a.AssessmentTypeId == 1).Take(30))
            a.IsPublished = false;

        // --- duplicate names for Distinct / GroupBy / set ops ---
        foreach (var t in db.UserList
                     .Where(x => x.Email.Contains("@student.simulation.academy", StringComparison.Ordinal) && !x.IsDeleted)
                     .Skip(50)
                     .Take(36))
        {
            t.FirstName = "Omar";
            t.LastName = "Hassan";
        }

        // --- empty sections (GroupJoin / DefaultIfEmpty / Any false) ---
        long nextSectionId = db.SectionList.Max(s => s.Id) + 1;
        long nextSiId = db.SectionInstructorList.Max(si => si.Id) + 1;
        var emptyCourse = db.CourseList.First(c => c.IsActive);
        var term = db.AcademicTermList.First(t => t.Id == 6);
        var instructor = db.InstructorList.First();
        for (var i = 0; i < 5; i++)
        {
            var section = new Section
            {
                Id = nextSectionId++,
                CourseId = emptyCourse.Id,
                TermId = term.Id,
                SectionCode = $"EMPTY-{emptyCourse.Code}-{i + 1}",
                Capacity = 30,
                Location = "TBD",
                CreatedAtUtc = now,
                DeliveryMode = 1,
                Status = 1
            };
            db.SectionList.Add(section);
            db.SectionInstructorList.Add(new SectionInstructor
            {
                Id = nextSiId++,
                SectionId = section.Id,
                InstructorId = instructor.Id,
                IsPrimary = true,
                AssignedAtUtc = now
            });
            // intentionally no enrollments
        }

        // --- students with zero enrollments (left join / Except) ---
        var enrolledStudentIds = db.EnrollmentList.Select(e => e.StudentId).ToHashSet();
        var orphans = db.StudentList.Where(s => !enrolledStudentIds.Contains(s.Id)).Take(20).ToList();
        // If too few orphans, clear enrollments for some students (and dependent rows for FK integrity)
        if (orphans.Count < 20)
        {
            foreach (var s in db.StudentList.OrderByDescending(x => x.Id).Take(20))
            {
                var enrollmentIds = db.EnrollmentList.Where(e => e.StudentId == s.Id).Select(e => e.Id).ToHashSet();
                if (enrollmentIds.Count == 0) continue;

                var attemptIds = db.AssessmentAttemptList
                    .Where(a => enrollmentIds.Contains(a.EnrollmentId))
                    .Select(a => a.Id)
                    .ToHashSet();
                db.AttemptAnswerList.RemoveAll(a => attemptIds.Contains(a.AssessmentAttemptId));
                db.AssessmentAttemptList.RemoveAll(a => attemptIds.Contains(a.Id));
                db.AttendanceRecordList.RemoveAll(r => enrollmentIds.Contains(r.EnrollmentId));
                foreach (var item in db.InvoiceItemList.Where(i => i.EnrollmentId is long eid && enrollmentIds.Contains(eid)))
                    item.EnrollmentId = null;
                db.EnrollmentList.RemoveAll(e => enrollmentIds.Contains(e.Id));
            }
        }

        // --- in-progress attempts: null Score / not submitted (null filters) ---
        foreach (var attempt in db.AssessmentAttemptList.Take(80))
        {
            attempt.Score = null;
            attempt.SubmittedAtUtc = null;
            attempt.GradedAtUtc = null;
            attempt.GradedByUserId = null;
            attempt.Status = 1;
        }

        // --- unpaid invoices already exist; ensure some zero-payment + fully paid mix ---
        foreach (var inv in db.InvoiceList.Take(25))
        {
            inv.PaidAmount = 0;
            inv.Status = 1;
        }

        // --- inactive questions for OfType-style filters via flags ---
        foreach (var q in db.QuestionList.Take(40))
            q.IsActive = false;

        // --- ensure Concat/Union material: second set of department codes already unique ---
        // Add a few soft-deleted roles for set demos
        db.RoleList.Add(new Role
        {
            Id = 99,
            Code = "archived_guest",
            Name = "Archived Guest",
            Description = "Soft-deleted role for LINQ set demos",
            IsSystem = false,
            IsDeleted = true
        });
    }
}
