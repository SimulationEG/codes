using LmsLinq.Models;

namespace LmsLinq.Data;

/// <summary>
/// In-memory LMS database. Every table is exposed as a List for LINQ quizzes.
/// </summary>
public sealed class LmsDb
{
    // ---- academic ----
    public List<Department> DepartmentList { get; } = [];
    public List<AcademicProgram> ProgramList { get; } = [];
    public List<Course> CourseList { get; } = [];
    public List<ProgramCourse> ProgramCourseList { get; } = [];
    public List<CoursePrerequisite> CoursePrerequisiteList { get; } = [];

    // ---- identity ----
    public List<User> UserList { get; } = [];
    public List<Role> RoleList { get; } = [];
    public List<UserRole> UserRoleList { get; } = [];
    public List<StudentProfile> StudentList { get; } = [];
    public List<InstructorProfile> InstructorList { get; } = [];
    public List<ProgramMembership> ProgramMembershipList { get; } = [];

    // ---- delivery ----
    public List<AcademicTerm> AcademicTermList { get; } = [];
    public List<Section> SectionList { get; } = [];
    public List<SectionInstructor> SectionInstructorList { get; } = [];
    public List<SectionMeetingSlot> SectionMeetingSlotList { get; } = [];
    public List<Enrollment> EnrollmentList { get; } = [];

    // ---- content ----
    public List<CourseModule> CourseModuleList { get; } = [];
    public List<Lesson> LessonList { get; } = [];
    public List<LessonVersion> LessonVersionList { get; } = [];
    public List<LearningResource> LearningResourceList { get; } = [];
    public List<LearningResourceVersion> LearningResourceVersionList { get; } = [];

    // ---- assessment ----
    public List<Question> QuestionList { get; } = [];
    public List<QuestionChoice> QuestionChoiceList { get; } = [];
    public List<Assessment> AssessmentsList { get; } = [];
    public List<AssessmentQuestion> AssessmentQuestionList { get; } = [];
    public List<AssessmentAttempt> AssessmentAttemptList { get; } = [];
    public List<AttemptAnswer> AttemptAnswerList { get; } = [];

    // ---- attendance ----
    public List<AttendanceSession> AttendanceSessionList { get; } = [];
    public List<AttendanceRecord> AttendanceRecordList { get; } = [];

    // ---- communication ----
    public List<Announcement> AnnouncementList { get; } = [];

    // ---- finance ----
    public List<Invoice> InvoiceList { get; } = [];
    public List<InvoiceItem> InvoiceItemList { get; } = [];
    public List<Payment> PaymentList { get; } = [];

    // ---- operations ----
    public List<AuditLog> AuditLogList { get; } = [];

    // ---- ref ----
    public List<AssessmentType> AssessmentTypeList { get; } = [];
    public List<AttendanceStatus> AttendanceStatusList { get; } = [];
    public List<EnrollmentStatus> EnrollmentStatusList { get; } = [];
    public List<PaymentMethod> PaymentMethodList { get; } = [];

    public static LmsDb CreateSeeded(int? seed = 42)
    {
        var db = new LmsDb();
        LmsSeeder.Seed(db, seed ?? 42);
        return db;
    }

    public void PrintCounts()
    {
        Console.WriteLine("=== LmsDb — all lists ===");
        Console.WriteLine($"DepartmentList:              {DepartmentList.Count}");
        Console.WriteLine($"ProgramList:                 {ProgramList.Count}");
        Console.WriteLine($"CourseList:                  {CourseList.Count}");
        Console.WriteLine($"ProgramCourseList:           {ProgramCourseList.Count}");
        Console.WriteLine($"CoursePrerequisiteList:      {CoursePrerequisiteList.Count}");
        Console.WriteLine($"UserList:                    {UserList.Count}");
        Console.WriteLine($"RoleList:                    {RoleList.Count}");
        Console.WriteLine($"UserRoleList:                {UserRoleList.Count}");
        Console.WriteLine($"StudentList:                 {StudentList.Count}");
        Console.WriteLine($"InstructorList:              {InstructorList.Count}");
        Console.WriteLine($"ProgramMembershipList:       {ProgramMembershipList.Count}");
        Console.WriteLine($"AcademicTermList:            {AcademicTermList.Count}");
        Console.WriteLine($"SectionList:                 {SectionList.Count}");
        Console.WriteLine($"SectionInstructorList:       {SectionInstructorList.Count}");
        Console.WriteLine($"SectionMeetingSlotList:      {SectionMeetingSlotList.Count}");
        Console.WriteLine($"EnrollmentList:              {EnrollmentList.Count}");
        Console.WriteLine($"CourseModuleList:            {CourseModuleList.Count}");
        Console.WriteLine($"LessonList:                  {LessonList.Count}");
        Console.WriteLine($"LessonVersionList:           {LessonVersionList.Count}");
        Console.WriteLine($"LearningResourceList:        {LearningResourceList.Count}");
        Console.WriteLine($"LearningResourceVersionList: {LearningResourceVersionList.Count}");
        Console.WriteLine($"QuestionList:                {QuestionList.Count}");
        Console.WriteLine($"QuestionChoiceList:          {QuestionChoiceList.Count}");
        Console.WriteLine($"AssessmentsList:             {AssessmentsList.Count}");
        Console.WriteLine($"AssessmentQuestionList:      {AssessmentQuestionList.Count}");
        Console.WriteLine($"AssessmentAttemptList:       {AssessmentAttemptList.Count}");
        Console.WriteLine($"AttemptAnswerList:           {AttemptAnswerList.Count}");
        Console.WriteLine($"AttendanceSessionList:       {AttendanceSessionList.Count}");
        Console.WriteLine($"AttendanceRecordList:        {AttendanceRecordList.Count}");
        Console.WriteLine($"AnnouncementList:            {AnnouncementList.Count}");
        Console.WriteLine($"InvoiceList:                 {InvoiceList.Count}");
        Console.WriteLine($"InvoiceItemList:             {InvoiceItemList.Count}");
        Console.WriteLine($"PaymentList:                 {PaymentList.Count}");
        Console.WriteLine($"AuditLogList:                {AuditLogList.Count}");
        Console.WriteLine($"AssessmentTypeList:          {AssessmentTypeList.Count}");
        Console.WriteLine($"AttendanceStatusList:        {AttendanceStatusList.Count}");
        Console.WriteLine($"EnrollmentStatusList:        {EnrollmentStatusList.Count}");
        Console.WriteLine($"PaymentMethodList:           {PaymentMethodList.Count}");
    }
}
