# LINQ — Realistic LmsTrainingLab data (.NET 10)

Pure **C#** console app (no EF, no SQL). Full LMS schema as classes + **large realistic Egyptian academy seed** for many different LINQ quizzes.

## Repo

https://github.com/SimulationEG/LINQ

Starter (TODOs only): https://github.com/SimulationEG/LINQ-Starter

## Run

```bash
dotnet run --project LmsLinq -c Release
```

```csharp
var db = LmsDb.CreateSeeded(seed: 42);
// then query any *List below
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

- `Models/{Academic,Identity,Delivery,...}/` — one class per file (38 entities)  
- `Data/LmsDb.cs` — every `*List`  
- `Data/LmsSeeder.cs` + `Data/Seed/LmsSeeder.*.cs` — partial seeder by area  
- `Program.cs` — sample LINQ demos  

Org: **SimulationEG**
