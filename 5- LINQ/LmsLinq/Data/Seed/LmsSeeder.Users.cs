using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedUsers(LmsDb db, Random rng, DateTime now)
    {
        long userId = 1;
        long studentId = 1;
        long instructorId = 1;
        long membershipId = 1;
        long userRoleId = 1;

        void AddRole(long uid, short roleId) =>
            db.UserRoleList.Add(new UserRole
            {
                Id = userRoleId++,
                UserId = uid,
                RoleId = roleId,
                AssignedAtUtc = now.AddDays(-rng.Next(100, 900)),
                AssignedByUserId = 1
            });

        // Staff
        for (var i = 0; i < 12; i++)
        {
            var first = FirstNames[i % FirstNames.Length];
            var last = LastNames[(i * 3) % LastNames.Length];
            var u = MakeUser(userId++, first, last, now, rng, $"staff{i + 1:00}");
            db.UserList.Add(u);
            AddRole(u.Id, i < 3 ? (short)1 : (short)4);
        }

        // Instructors (~120)
        for (var i = 0; i < 120; i++)
        {
            var first = FirstNames[rng.Next(FirstNames.Length)];
            var last = LastNames[rng.Next(LastNames.Length)];
            var u = MakeUser(userId++, first, last, now, rng, $"inst{i + 1:000}");
            db.UserList.Add(u);
            AddRole(u.Id, 2);
            if (rng.NextDouble() < 0.15)
                AddRole(u.Id, 5);

            var deptId = db.DepartmentList[i % db.DepartmentList.Count].Id;
            db.InstructorList.Add(new InstructorProfile
            {
                Id = instructorId++,
                UserId = u.Id,
                EmployeeNumber = $"EMP-{2015 + (i % 10)}-{1000 + i}",
                DepartmentId = deptId,
                HireDate = DateOnly.FromDateTime(now.AddYears(-rng.Next(1, 18)).AddDays(-rng.Next(0, 300)).Date),
                AcademicTitle = AcademicTitles[Math.Min(AcademicTitles.Length - 1, i % AcademicTitles.Length)],
                Biography = $"{AcademicTitles[i % AcademicTitles.Length]} in {db.DepartmentList.First(d => d.Id == deptId).Name}. Based in {Cities[rng.Next(Cities.Length)]}."
            });
        }

        // Students (~1200) — enough variety for many LINQ quizzes
        for (var i = 0; i < 1200; i++)
        {
            var first = FirstNames[rng.Next(FirstNames.Length)];
            var last = LastNames[rng.Next(LastNames.Length)];
            var u = MakeUser(userId++, first, last, now, rng, $"stu{i + 1:0000}");
            u.Email = $"{first}.{last}.{i + 1}@student.simulation.academy".ToLowerInvariant();
            db.UserList.Add(u);
            AddRole(u.Id, 3);

            var year = 2020 + (i % 6);
            var gpa = Math.Round(1.8m + (decimal)rng.NextDouble() * 2.2m, 2);
            if (gpa > 4.0m) gpa = 4.0m;

            db.StudentList.Add(new StudentProfile
            {
                Id = studentId,
                UserId = u.Id,
                StudentNumber = $"S{year}{i + 1:00000}",
                AdmissionDate = new DateOnly(year, rng.Next(0, 2) == 0 ? 9 : 2, rng.Next(1, 28)),
                ExpectedGraduationDate = new DateOnly(year + 4, 6, 30),
                CurrentGpa = gpa,
                EmergencyContactName = $"{LastNames[rng.Next(LastNames.Length)]} {FirstNames[rng.Next(FirstNames.Length)]}",
                EmergencyContactPhone = $"+20{rng.Next(10, 13)}{rng.Next(10000000, 99999999)}"
            });

            var program = db.ProgramList[rng.Next(db.ProgramList.Count)];
            db.ProgramMembershipList.Add(new ProgramMembership
            {
                Id = membershipId++,
                StudentId = studentId,
                ProgramId = program.Id,
                JoinedAtUtc = now.AddDays(-rng.Next(30, 1400)),
                IsActive = rng.NextDouble() > 0.05
            });
            studentId++;
        }
    }

    private static User MakeUser(long id, string first, string last, DateTime now, Random rng, string localPart)
    {
        return new User
        {
            Id = id,
            Email = $"{localPart}@simulation.academy",
            PasswordHash = $"pbkdf2-sha256:{id:x}",
            FirstName = first,
            LastName = last,
            PhoneNumber = $"+2010{rng.Next(10000000, 99999999)}",
            LastLoginAtUtc = now.AddHours(-rng.Next(1, 2000)),
            CreatedAtUtc = now.AddDays(-rng.Next(60, 2000)),
            UpdatedAtUtc = now.AddDays(-rng.Next(0, 60)),
            Status = (byte)(rng.NextDouble() < 0.97 ? 1 : 2)
        };
    }
}
