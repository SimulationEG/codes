using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedContent(LmsDb db, Random rng, DateTime now)
    {
        long moduleId = 1, lessonId = 1, lessonVerId = 1, resourceId = 1, resourceVerId = 1;
        var publisher = db.InstructorList[0].UserId;

        foreach (var course in db.CourseList)
        {
            for (var m = 1; m <= 6; m++)
            {
                var module = new CourseModule
                {
                    Id = moduleId++,
                    CourseId = course.Id,
                    Title = $"Module {m}: {course.Title} — Part {m}",
                    Description = $"Learning outcomes for {course.Code} module {m}.",
                    SortOrder = (short)m,
                    IsPublished = m <= 5 || rng.NextDouble() > 0.3
                };
                db.CourseModuleList.Add(module);

                for (var l = 1; l <= 4; l++)
                {
                    var lesson = new Lesson
                    {
                        Id = lessonId++,
                        ModuleId = module.Id,
                        Title = $"{course.Code} M{m}L{l}: Core concepts",
                        ContentHtml = $"<h2>{course.Title}</h2><p>Lesson {m}.{l} covers practical examples, exercises, and reading.</p>",
                        EstimatedMinutes = (short)(25 + rng.Next(0, 50)),
                        SortOrder = (short)l,
                        IsPublished = true,
                        PublishedAtUtc = now.AddDays(-90 + m * 7 + l)
                    };
                    db.LessonList.Add(lesson);

                    db.LessonVersionList.Add(new LessonVersion
                    {
                        Id = lessonVerId++,
                        LessonId = lesson.Id,
                        VersionNumber = 1,
                        Title = lesson.Title,
                        ContentHtml = lesson.ContentHtml,
                        EstimatedMinutes = lesson.EstimatedMinutes,
                        ChangeNote = "Published for term use",
                        PublishedAtUtc = lesson.PublishedAtUtc ?? now,
                        PublishedByUserId = publisher,
                        IsCurrent = true
                    });

                    for (var r = 1; r <= 2; r++)
                    {
                        var resource = new LearningResource
                        {
                            Id = resourceId++,
                            LessonId = lesson.Id,
                            Title = r == 1 ? $"Slides — {lesson.Title}" : $"Worksheet — {lesson.Title}",
                            ResourceUrl = $"https://cdn.simulation.academy/{course.Code}/m{m}/l{l}/r{r}.pdf",
                            StorageKey = $"{course.Code}/m{m}/l{l}/r{r}.pdf",
                            SortOrder = (short)r,
                            IsDownloadable = true,
                            ResourceType = (byte)r
                        };
                        db.LearningResourceList.Add(resource);
                        db.LearningResourceVersionList.Add(new LearningResourceVersion
                        {
                            Id = resourceVerId++,
                            LearningResourceId = resource.Id,
                            VersionNumber = 1,
                            Title = resource.Title,
                            ResourceType = resource.ResourceType,
                            ResourceUrl = resource.ResourceUrl,
                            StorageKey = resource.StorageKey,
                            IsDownloadable = true,
                            ChangeNote = "v1",
                            PublishedAtUtc = now.AddDays(-80),
                            PublishedByUserId = publisher,
                            IsCurrent = true
                        });
                    }
                }
            }
        }
    }
}
