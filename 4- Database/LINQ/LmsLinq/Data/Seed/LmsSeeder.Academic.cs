using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedAcademic(LmsDb db, DateTime now)
    {
        for (var i = 0; i < Departments.Length; i++)
        {
            var d = Departments[i];
            db.DepartmentList.Add(new Department
            {
                Id = i + 1,
                Code = d.Code,
                Name = d.Name,
                Description = $"{d.Name} department — Simulation Academy Faculty of Computing & Business.",
                IsActive = true,
                CreatedAtUtc = now.AddYears(-8).AddDays(i * 10)
            });
        }

        var programId = 1;
        foreach (var dept in db.DepartmentList)
        {
            for (var p = 0; p < ProgramTracks.Length; p++)
            {
                db.ProgramList.Add(new AcademicProgram
                {
                    Id = programId++,
                    DepartmentId = dept.Id,
                    Code = $"{dept.Code}-{(p + 1):00}",
                    Name = $"{dept.Name} — {ProgramTracks[p]}",
                    Description = $"{ProgramTracks[p]} track in {dept.Name}.",
                    DurationTerms = (byte)(p == 2 ? 4 : 8),
                    RequiredCredits = p == 2 ? 60 : 132,
                    IsActive = true
                });
            }
        }

        var courseId = 1;
        for (var di = 0; di < Departments.Length; di++)
        {
            var dept = Departments[di];
            for (var c = 0; c < dept.Courses.Length; c++)
            {
                var level = 100 + (c / 4) * 100 + (c % 4) + 1;
                db.CourseList.Add(new Course
                {
                    Id = courseId++,
                    DepartmentId = di + 1,
                    Code = $"{dept.Code}{level}",
                    Title = dept.Courses[c],
                    Description = $"Credit course: {dept.Courses[c]} ({dept.Name}). Includes lectures, labs, and continuous assessment.",
                    CreditHours = c % 3 == 0 ? 4 : 3,
                    PassingScore = 60,
                    IsActive = true,
                    CreatedAtUtc = now.AddYears(-5).AddDays(c * 3 + di)
                });
            }
        }

        long pcId = 1;
        foreach (var program in db.ProgramList)
        {
            var courses = db.CourseList.Where(c => c.DepartmentId == program.DepartmentId).OrderBy(c => c.Id).ToList();
            for (var i = 0; i < courses.Count; i++)
            {
                db.ProgramCourseList.Add(new ProgramCourse
                {
                    Id = pcId++,
                    ProgramId = program.Id,
                    CourseId = courses[i].Id,
                    RecommendedTerm = (byte)(i / 2 + 1),
                    IsRequired = i < courses.Count - 2
                });
            }
        }

        long prereqId = 1;
        foreach (var dept in db.DepartmentList)
        {
            var courses = db.CourseList.Where(c => c.DepartmentId == dept.Id).OrderBy(c => c.Id).ToList();
            for (var i = 1; i < courses.Count; i++)
            {
                if (i % 2 == 1)
                {
                    db.CoursePrerequisiteList.Add(new CoursePrerequisite
                    {
                        Id = prereqId++,
                        CourseId = courses[i].Id,
                        PrerequisiteCourseId = courses[i - 1].Id,
                        MinimumGradePercent = 60
                    });
                }
            }
        }
    }
}
