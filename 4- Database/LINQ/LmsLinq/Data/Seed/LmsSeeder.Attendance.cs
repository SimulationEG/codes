using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedAttendance(LmsDb db, Random rng, DateTime now)
    {
        long sessionId = 1, recordId = 1;
        // Focus on current/recent sections for volume without exploding memory forever
        foreach (var section in db.SectionList.Where(s => s.TermId >= 4))
        {
            var primary = db.SectionInstructorList.First(si => si.SectionId == section.Id && si.IsPrimary);
            var userId = db.InstructorList.First(i => i.Id == primary.InstructorId).UserId;
            var enrollments = db.EnrollmentList.Where(e => e.SectionId == section.Id && e.EnrollmentStatusId == 1).ToList();
            if (enrollments.Count == 0) continue;

            for (var week = 0; week < 10; week++)
            {
                var date = DateOnly.FromDateTime(now.AddDays(-70 + week * 7).Date);
                var session = new AttendanceSession
                {
                    Id = sessionId++,
                    SectionId = section.Id,
                    SessionDate = date,
                    StartsAtUtc = date.ToDateTime(new TimeOnly(10, 0), DateTimeKind.Utc),
                    EndsAtUtc = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc),
                    Topic = $"Week {week + 1} — lecture & discussion",
                    CreatedByUserId = userId,
                    CreatedAtUtc = date.ToDateTime(new TimeOnly(12, 30), DateTimeKind.Utc)
                };
                db.AttendanceSessionList.Add(session);

                foreach (var enrollment in enrollments)
                {
                    var status = (byte)(rng.NextDouble() switch
                    {
                        < 0.72 => 1,
                        < 0.82 => 3,
                        < 0.90 => 2,
                        < 0.96 => 4,
                        _ => 5
                    });
                    db.AttendanceRecordList.Add(new AttendanceRecord
                    {
                        Id = recordId++,
                        AttendanceSessionId = session.Id,
                        EnrollmentId = enrollment.Id,
                        AttendanceStatusId = status,
                        MinutesLate = status == 3 ? (short)rng.Next(5, 35) : (short)0,
                        Notes = status == 4 ? "Medical / documented excuse" : null,
                        RecordedByUserId = userId,
                        RecordedAtUtc = session.StartsAtUtc.AddMinutes(15)
                    });
                }
            }
        }
    }
}
