using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedCommunication(LmsDb db, Random rng, DateTime now)
    {
        long id = 1;
        foreach (var section in db.SectionList.Where(s => s.TermId >= 4))
        {
            var primary = db.SectionInstructorList.First(si => si.SectionId == section.Id && si.IsPrimary);
            var userId = db.InstructorList.First(i => i.Id == primary.InstructorId).UserId;
            var count = rng.Next(2, 6);
            for (var i = 0; i < count; i++)
            {
                db.AnnouncementList.Add(new Announcement
                {
                    Id = id++,
                    SectionId = section.Id,
                    Title = $"{section.SectionCode}: update #{i + 1}",
                    Body = AnnouncementTemplates[rng.Next(AnnouncementTemplates.Length)],
                    PublishedAtUtc = now.AddDays(-rng.Next(1, 40)),
                    ExpiresAtUtc = now.AddDays(rng.Next(7, 60)),
                    CreatedByUserId = userId,
                    CreatedAtUtc = now.AddDays(-rng.Next(1, 40)),
                    UpdatedAtUtc = now.AddDays(-rng.Next(0, 10)),
                    Status = 1
                });
            }
        }
    }
}
