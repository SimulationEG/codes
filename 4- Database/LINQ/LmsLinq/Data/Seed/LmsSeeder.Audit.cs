using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedAudit(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        var actions = new[] { "CREATE", "UPDATE", "DELETE", "LOGIN", "ENROLL", "GRADE", "PAY", "PUBLISH_QUIZ", "SUBMIT_ATTEMPT" };
        var entities = new[]
        {
            ("identity", "Users"), ("delivery", "Enrollments"), ("assessment", "Assessments"),
            ("assessment", "AssessmentAttempts"), ("finance", "Payments"), ("attendance", "AttendanceRecords")
        };

        for (var i = 0; i < 2500; i++)
        {
            var (schema, name) = entities[rng.Next(entities.Length)];
            var actor = db.UserList[rng.Next(db.UserList.Count)];
            db.AuditLogList.Add(new AuditLog
            {
                Id = id++,
                OccurredAtUtc = now.AddMinutes(-rng.Next(0, 120000)),
                ActorUserId = actor.Id,
                ActionCode = actions[rng.Next(actions.Length)],
                EntitySchema = schema,
                EntityName = name,
                EntityKey = rng.Next(1, 20000).ToString(),
                CorrelationId = Guid.NewGuid(),
                ClientIpAddress = $"10.{rng.Next(0, 5)}.{rng.Next(0, 255)}.{rng.Next(1, 255)}"
            });
        }
    }
}
