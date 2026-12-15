# LINQ — Realistic LmsTrainingLab data (.NET 10)

Pure **C#** console app (no EF, no SQL). Full LMS schema as classes + **large realistic Egyptian academy seed** for many different LINQ quizzes.

## Repo

https://github.com/SimulationEG/LINQ

Starter (TODOs only — use this for assignments): https://github.com/SimulationEG/LINQ-Starter

## Open in Visual Studio (students)

1. Install **Visual Studio 2022 or 2026** with the **.NET desktop development** workload (and **.NET 10 SDK**).
2. Clone:

```bash
git clone https://github.com/SimulationEG/LINQ.git
cd LINQ
```

3. Double-click **`LmsLinq.sln`** (or **File → Open → Project/Solution** and select it).  
   Visual Studio may prompt from **`.vsconfig`** to install any missing components — accept that.
4. Press **F5** (or **Ctrl+F5**) to run. Edit LINQ in `LmsLinq/Program.cs`.

You can also open the folder in VS (**File → Open → Folder**) and it will detect the solution.

### CLI alternative

```bash
dotnet run --project LmsLinq -c Release
```

```csharp
var db = LmsDb.CreateSeeded(seed: 42);
// then query any *List below — navigations are wired after seed
```

## All exposed lists (`LmsDb`)

| List | Approx rows (seed 42) |
|---|---|
| `DepartmentList` | 8 |
| `ProgramList` | 24 |
| `CourseList` | 128 (real course titles) |
| `ProgramCourseList` | 384 |
| `CoursePrerequisiteList` | 64 |
| `UserList` | ~1.3k |
| `RoleList` / `UserRoleList` | roles + links |
| `StudentList` | **1200** |
| `InstructorList` | **120** |
| `ProgramMembershipList` | 1200 |
| `AcademicTermList` | 6 |
| `SectionList` | ~1.1k |
| `SectionInstructorList` | ~1.5k |
| `SectionMeetingSlotList` | ~1.1k |
| `EnrollmentList` | **~32k** |
| `CourseModuleList` / `LessonList` / resources | content tree |
| `QuestionList` / `QuestionChoiceList` | rich banks |
| `AssessmentsList` | **~15k** (many quiz variants) |
| `AssessmentQuestionList` | ~99k |
| `AssessmentAttemptList` | **~157k** |
| `AttemptAnswerList` | **~1M** |
| `AttendanceSessionList` / `AttendanceRecordList` | large |
| `AnnouncementList` | ~2.6k |
| `InvoiceList` / `InvoiceItemList` / `PaymentList` | EGP finance |
| `AuditLogList` | 2500 |
| `AssessmentTypeList` / `AttendanceStatusList` / `EnrollmentStatusList` / `PaymentMethodList` | refs |

## Layout

- `LmsLinq.sln` / `LmsLinq.slnx` — open this in Visual Studio  
- `.vsconfig` — auto-prompts missing VS workloads  
- `Models/{Academic,Identity,Delivery,...}/` — one class per file (38 entities)  
- `Data/LmsDb.cs` — every `*List`  
- `Data/LmsSeeder.cs` + `Data/Seed/LmsSeeder.*.cs` — partial seeder by area  
- `Data/Seed/LmsSeeder.Navigations.cs` — wires EF-style navigations after seed  
- `Program.cs` — sample LINQ demos  

## Navigations (EF Core style)

Every entity keeps its FK ids **and** has navigations (single item + lists) filled after seed:

```csharp
// Instead of join:
db.EnrollmentList
  .Where(e => e.FinalScore >= 90)
  .Select(e => new {
      e.Student.User.FirstName,
      Course = e.Section.Course.Title,
      Dept = e.Section.Course.Department.Name
  });
```

Org: **SimulationEG**
