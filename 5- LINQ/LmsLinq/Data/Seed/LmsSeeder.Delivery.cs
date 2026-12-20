using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedDelivery(LmsDb db, Random rng, DateTime now)
    {
        db.AcademicTermList.AddRange(
        [
            Term(1, 2023, "2023-FALL", "Fall 2023", 2023, 9, 1, 2023, 12, 21, 2),
            Term(2, 2024, "2024-SPRING", "Spring 2024", 2024, 2, 3, 2024, 5, 30, 2),
            Term(3, 2024, "2024-FALL", "Fall 2024", 2024, 9, 1, 2024, 12, 20, 2),
            Term(4, 2025, "2025-SPRING", "Spring 2025", 2025, 2, 1, 2025, 5, 29, 2),
            Term(5, 2025, "2025-FALL", "Fall 2025", 2025, 9, 1, 2025, 12, 18, 1),
            Term(6, 2026, "2026-SPRING", "Spring 2026", 2026, 2, 1, 2026, 5, 28, 1)
        ]);

        long sectionId = 1;
        long siId = 1;
        long slotId = 1;

        foreach (var term in db.AcademicTermList)
        {
            foreach (var course in db.CourseList)
            {
                // More sections on current terms; lighter history on older terms.
                var sectionCount = term.Id >= 5 ? rng.Next(2, 4) : 1;
                for (var s = 1; s <= sectionCount; s++)
                {
                    var section = new Section
                    {
                        Id = sectionId++,
                        CourseId = course.Id,
                        TermId = term.Id,
                        SectionCode = $"{course.Code}-T{term.Id}-S{s}",
                        Capacity = (short)rng.Next(28, 48),
                        Location = Halls[rng.Next(Halls.Length)],
                        CreatedAtUtc = term.StartDate.ToDateTime(TimeOnly.MinValue).AddDays(-40),
                        DeliveryMode = (byte)rng.Next(1, 4),
                        Status = term.Status == 1 ? (byte)1 : (byte)2
                    };
                    db.SectionList.Add(section);

                    var pool = db.InstructorList.Where(i => i.DepartmentId == course.DepartmentId).ToList();
                    if (pool.Count == 0)
                        pool = db.InstructorList;
                    var instructor = pool[rng.Next(pool.Count)];

                    db.SectionInstructorList.Add(new SectionInstructor
                    {
                        Id = siId++,
                        SectionId = section.Id,
                        InstructorId = instructor.Id,
                        IsPrimary = true,
                        AssignedAtUtc = section.CreatedAtUtc.AddDays(2)
                    });

                    if (rng.NextDouble() < 0.35)
                    {
                        var ta = pool[rng.Next(pool.Count)];
                        if (ta.Id != instructor.Id)
                        {
                            db.SectionInstructorList.Add(new SectionInstructor
                            {
                                Id = siId++,
                                SectionId = section.Id,
                                InstructorId = ta.Id,
                                IsPrimary = false,
                                AssignedAtUtc = section.CreatedAtUtc.AddDays(3)
                            });
                        }
                    }

                    var day = Days[rng.Next(Days.Length)];
                    var startHour = 8 + rng.Next(0, 8);
                    db.SectionMeetingSlotList.Add(new SectionMeetingSlot
                    {
                        Id = slotId++,
                        SectionId = section.Id,
                        DayCode = day,
                        StartTime = new TimeOnly(startHour, rng.Next(0, 2) == 0 ? 0 : 30),
                        EndTime = new TimeOnly(startHour + 2, rng.Next(0, 2) == 0 ? 0 : 30)
                    });
                }
            }
        }

        long enrollmentId = 1;
        var membershipByStudent = db.ProgramMembershipList
            .GroupBy(m => m.StudentId)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var section in db.SectionList)
        {
            var course = db.CourseList.First(c => c.Id == section.CourseId);
            var deptProgramIds = db.ProgramList.Where(p => p.DepartmentId == course.DepartmentId).Select(p => p.Id).ToHashSet();
            var candidates = new List<StudentProfile>(50);
            foreach (var s in db.StudentList)
            {
                if (!membershipByStudent.TryGetValue(s.Id, out var m)) continue;
                if (deptProgramIds.Contains(m.ProgramId) || rng.NextDouble() < 0.05)
                    candidates.Add(s);
            }
            // shuffle lightly
            for (var i = candidates.Count - 1; i > 0; i--)
            {
                var j = rng.Next(i + 1);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }
            var take = rng.Next(18, Math.Min((int)section.Capacity + 5, 40));
            var candidateStudents = candidates.Take(take).ToList();

            var waitPos = 0;
            foreach (var student in candidateStudents)
            {
                if (!membershipByStudent.TryGetValue(student.Id, out var membership))
                    continue;

                byte statusId = 1;
                var roll = rng.NextDouble();
                if (roll < 0.06) statusId = 4;
                else if (roll < 0.11) statusId = 3;
                else if (roll < 0.14) statusId = 6;
                else if (section.Status == 2 && roll < 0.45) statusId = 2;
                else if (section.Status == 2 && roll < 0.52) statusId = 5;

                decimal? score = null;
                string? grade = null;
                if (statusId is 2 or 5)
                {
                    var raw = 35 + rng.NextDouble() * 65;
                    score = Math.Round((decimal)raw, 2);
                    grade = GradeFromScore(raw);
                    statusId = score >= course.PassingScore ? (byte)2 : (byte)5;
                }

                db.EnrollmentList.Add(new Enrollment
                {
                    Id = enrollmentId++,
                    SectionId = section.Id,
                    StudentId = student.Id,
                    EnrollmentStatusId = statusId,
                    EnrolledAtUtc = section.CreatedAtUtc.AddDays(rng.Next(1, 25)),
                    CompletedAtUtc = statusId is 2 or 5 ? section.CreatedAtUtc.AddDays(100) : null,
                    FinalScore = score,
                    FinalGrade = grade,
                    ProgramMembershipId = membership.Id,
                    WaitlistPosition = statusId == 4 ? ++waitPos : null
                });
            }
        }
    }

    private static AcademicTerm Term(
        int id, short year, string code, string name,
        int sy, int sm, int sd, int ey, int em, int ed, byte status) => new()
    {
        Id = id,
        AcademicYear = year,
        TermCode = code,
        Name = name,
        StartDate = new DateOnly(sy, sm, sd),
        EndDate = new DateOnly(ey, em, ed),
        RegistrationStartDate = new DateOnly(sy, sm, sd).AddDays(-30),
        RegistrationEndDate = new DateOnly(sy, sm, sd).AddDays(-5),
        Status = status
    };

    private static string GradeFromScore(double score) => score switch
    {
        >= 90 => "A",
        >= 85 => "A-",
        >= 80 => "B+",
        >= 75 => "B",
        >= 70 => "C+",
        >= 65 => "C",
        >= 60 => "D",
        _ => "F"
    };
}
