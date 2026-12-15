using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// Large realistic LmsTrainingLab seed (deterministic with a fixed seed).
/// Split across partial files under Data/Seed/.
/// </summary>
public static partial class LmsSeeder
{
    public static void Seed(LmsDb db, int seed)
    {
        var rng = new Random(seed);
        var now = new DateTime(2026, 3, 15, 10, 0, 0, DateTimeKind.Utc);

        SeedRef(db);
        SeedRoles(db);
        SeedAcademic(db, now);
        SeedUsers(db, rng, now);
        SeedDelivery(db, rng, now);
        SeedContent(db, rng, now);
        SeedAssessments(db, rng, now);
        SeedAttendance(db, rng, now);
        SeedFinance(db, rng, now);
        SeedCommunication(db, rng, now);
        SeedAudit(db, rng, now);
        SeedLinqEdgeCases(db, rng, now);
        WireNavigations(db);
    }
}
