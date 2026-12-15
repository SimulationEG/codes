using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);


// gpa > 2


// selectMany => allow projection
// source => studentProfile
// target => ernrollments

var names = db.DepartmentList
    .Where(d => d.Code == "CS")
    .SelectMany(d => d.Courses)
    .SelectMany(c => c.Sections)
    .Where(s => s.Term.TermCode == "2026-SPRING")
    .SelectMany(s => s.Instructors)
    .Select(t => t.Instructor.User.FirstName)
    .Distinct();