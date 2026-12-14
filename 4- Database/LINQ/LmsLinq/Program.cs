using LmsLinq.Data;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);
db.PrintCounts();
Console.WriteLine();

// ---------------------------------------------------------------------------
// Sample LINQ queries — edit / add your own using db.StudentList, db.AssessmentsList, ...
// ---------------------------------------------------------------------------

// 1) Students with GPA >= 3.5
var topStudents =
    from s in db.StudentList
    join u in db.UserList on s.UserId equals u.Id
    where s.CurrentGpa >= 3.5m
    orderby s.CurrentGpa descending
    select new { s.StudentNumber, u.FirstName, u.LastName, s.CurrentGpa };

Console.WriteLine("Top students (GPA >= 3.5): " + topStudents.Count());
foreach (var row in topStudents.Take(5))
    Console.WriteLine($"  {row.StudentNumber} {row.FirstName} {row.LastName} GPA={row.CurrentGpa}");

// 2) Assessments per type
var assessmentsByType =
    from a in db.AssessmentsList
    join t in db.AssessmentTypeList on a.AssessmentTypeId equals t.Id
    group a by t.Name into g
    orderby g.Count() descending
    select new { Type = g.Key, Count = g.Count() };

Console.WriteLine("\nAssessmentsList by type:");
foreach (var row in assessmentsByType)
    Console.WriteLine($"  {row.Type}: {row.Count}");

// 3) Average attempt score per course
var avgByCourse =
    from attempt in db.AssessmentAttemptList
    where attempt.Score != null
    join assessment in db.AssessmentsList on attempt.AssessmentId equals assessment.Id
    join section in db.SectionList on assessment.SectionId equals section.Id
    join course in db.CourseList on section.CourseId equals course.Id
    group attempt by course.Code into g
    select new { Course = g.Key, Avg = g.Average(x => x.Score!.Value) };

Console.WriteLine("\nAverage attempt score by course (top 5):");
foreach (var row in avgByCourse.OrderByDescending(x => x.Avg).Take(5))
    Console.WriteLine($"  {row.Course}: {row.Avg:0.00}");

// 4) Enrollment counts per section
var busySections =
    from e in db.EnrollmentList
    where e.EnrollmentStatusId == 1
    group e by e.SectionId into g
    join s in db.SectionList on g.Key equals s.Id
    orderby g.Count() descending
    select new { s.SectionCode, Count = g.Count(), s.Capacity };

Console.WriteLine("\nBusiest sections:");
foreach (var row in busySections.Take(5))
    Console.WriteLine($"  {row.SectionCode}: {row.Count}/{row.Capacity}");

// 5) Unpaid / partially paid invoices
var openInvoices =
    from inv in db.InvoiceList
    where inv.PaidAmount < inv.TotalAmount
    join st in db.StudentList on inv.StudentId equals st.Id
    join u in db.UserList on st.UserId equals u.Id
    orderby (inv.TotalAmount - inv.PaidAmount) descending
    select new
    {
        inv.InvoiceNumber,
        Student = u.FirstName + " " + u.LastName,
        Due = inv.TotalAmount - inv.PaidAmount
    };

Console.WriteLine("\nOpen invoices (top 5 by remaining):");
foreach (var row in openInvoices.Take(5))
    Console.WriteLine($"  {row.InvoiceNumber} | {row.Student} | due {row.Due:0.00}");

Console.WriteLine("\nDone. Explore db.*List properties and write more LINQ.");
