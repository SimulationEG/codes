using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    /// <summary>
    /// Fills EF-style navigations (reference + collection) from FK ids after all rows are seeded.
    /// Students can then write: enrollment.Section.Course.Title instead of manual joins.
    /// </summary>
    static void WireNavigations(LmsDb db)
    {
        var departments = db.DepartmentList.ToDictionary(x => x.Id);
        var programs = db.ProgramList.ToDictionary(x => x.Id);
        var courses = db.CourseList.ToDictionary(x => x.Id);
        var users = db.UserList.ToDictionary(x => x.Id);
        var roles = db.RoleList.ToDictionary(x => x.Id);
        var students = db.StudentList.ToDictionary(x => x.Id);
        var instructors = db.InstructorList.ToDictionary(x => x.Id);
        var memberships = db.ProgramMembershipList.ToDictionary(x => x.Id);
        var terms = db.AcademicTermList.ToDictionary(x => x.Id);
        var sections = db.SectionList.ToDictionary(x => x.Id);
        var enrollments = db.EnrollmentList.ToDictionary(x => x.Id);
        var modules = db.CourseModuleList.ToDictionary(x => x.Id);
        var lessons = db.LessonList.ToDictionary(x => x.Id);
        var resources = db.LearningResourceList.ToDictionary(x => x.Id);
        var questions = db.QuestionList.ToDictionary(x => x.Id);
        var choices = db.QuestionChoiceList.ToDictionary(x => x.Id);
        var assessments = db.AssessmentsList.ToDictionary(x => x.Id);
        var attempts = db.AssessmentAttemptList.ToDictionary(x => x.Id);
        var sessions = db.AttendanceSessionList.ToDictionary(x => x.Id);
        var invoices = db.InvoiceList.ToDictionary(x => x.Id);
        var assessmentTypes = db.AssessmentTypeList.ToDictionary(x => x.Id);
        var attendanceStatuses = db.AttendanceStatusList.ToDictionary(x => x.Id);
        var enrollmentStatuses = db.EnrollmentStatusList.ToDictionary(x => x.Id);
        var paymentMethods = db.PaymentMethodList.ToDictionary(x => x.Id);

        foreach (var p in db.ProgramList)
        {
            p.Department = departments[p.DepartmentId];
            p.Department.Programs.Add(p);
        }

        foreach (var c in db.CourseList)
        {
            c.Department = departments[c.DepartmentId];
            c.Department.Courses.Add(c);
        }

        foreach (var pc in db.ProgramCourseList)
        {
            pc.Program = programs[pc.ProgramId];
            pc.Course = courses[pc.CourseId];
            pc.Program.ProgramCourses.Add(pc);
            pc.Course.ProgramCourses.Add(pc);
        }

        foreach (var pr in db.CoursePrerequisiteList)
        {
            pr.Course = courses[pr.CourseId];
            pr.PrerequisiteCourse = courses[pr.PrerequisiteCourseId];
            pr.Course.Prerequisites.Add(pr);
            pr.PrerequisiteCourse.RequiredByCourses.Add(pr);
        }

        foreach (var ur in db.UserRoleList)
        {
            ur.User = users[ur.UserId];
            ur.Role = roles[ur.RoleId];
            ur.User.UserRoles.Add(ur);
            ur.Role.UserRoles.Add(ur);
            if (ur.AssignedByUserId is long assignedBy)
            {
                ur.AssignedByUser = users[assignedBy];
                ur.AssignedByUser.RolesAssignedByMe.Add(ur);
            }
        }

        foreach (var s in db.StudentList)
        {
            s.User = users[s.UserId];
            s.User.StudentProfile = s;
        }

        foreach (var i in db.InstructorList)
        {
            i.User = users[i.UserId];
            i.User.InstructorProfile = i;
            i.Department = departments[i.DepartmentId];
            i.Department.Instructors.Add(i);
        }

        foreach (var m in db.ProgramMembershipList)
        {
            m.Student = students[m.StudentId];
            m.Program = programs[m.ProgramId];
            m.Student.Memberships.Add(m);
            m.Program.Memberships.Add(m);
        }

        foreach (var sec in db.SectionList)
        {
            sec.Course = courses[sec.CourseId];
            sec.Term = terms[sec.TermId];
            sec.Course.Sections.Add(sec);
            sec.Term.Sections.Add(sec);
        }

        foreach (var si in db.SectionInstructorList)
        {
            si.Section = sections[si.SectionId];
            si.Instructor = instructors[si.InstructorId];
            si.Section.Instructors.Add(si);
            si.Instructor.SectionAssignments.Add(si);
        }

        foreach (var slot in db.SectionMeetingSlotList)
        {
            slot.Section = sections[slot.SectionId];
            slot.Section.MeetingSlots.Add(slot);
        }

        foreach (var e in db.EnrollmentList)
        {
            e.Section = sections[e.SectionId];
            e.Student = students[e.StudentId];
            e.EnrollmentStatus = enrollmentStatuses[e.EnrollmentStatusId];
            e.ProgramMembership = memberships[e.ProgramMembershipId];
            e.Section.Enrollments.Add(e);
            e.Student.Enrollments.Add(e);
            e.EnrollmentStatus.Enrollments.Add(e);
            e.ProgramMembership.Enrollments.Add(e);
        }

        foreach (var mod in db.CourseModuleList)
        {
            mod.Course = courses[mod.CourseId];
            mod.Course.Modules.Add(mod);
        }

        foreach (var lesson in db.LessonList)
        {
            lesson.Module = modules[lesson.ModuleId];
            lesson.Module.Lessons.Add(lesson);
        }

        foreach (var lv in db.LessonVersionList)
        {
            lv.Lesson = lessons[lv.LessonId];
            lv.PublishedByUser = users[lv.PublishedByUserId];
            lv.Lesson.Versions.Add(lv);
            lv.PublishedByUser.LessonVersionsPublished.Add(lv);
        }

        foreach (var res in db.LearningResourceList)
        {
            res.Lesson = lessons[res.LessonId];
            res.Lesson.Resources.Add(res);
        }

        foreach (var rv in db.LearningResourceVersionList)
        {
            rv.LearningResource = resources[rv.LearningResourceId];
            rv.PublishedByUser = users[rv.PublishedByUserId];
            rv.LearningResource.Versions.Add(rv);
            rv.PublishedByUser.ResourceVersionsPublished.Add(rv);
        }

        foreach (var q in db.QuestionList)
        {
            q.Course = courses[q.CourseId];
            q.CreatedByUser = users[q.CreatedByUserId];
            q.Course.Questions.Add(q);
            q.CreatedByUser.QuestionsCreated.Add(q);
        }

        foreach (var ch in db.QuestionChoiceList)
        {
            ch.Question = questions[ch.QuestionId];
            ch.Question.Choices.Add(ch);
        }

        foreach (var a in db.AssessmentsList)
        {
            a.Section = sections[a.SectionId];
            a.AssessmentType = assessmentTypes[a.AssessmentTypeId];
            a.CreatedByUser = users[a.CreatedByUserId];
            a.Section.Assessments.Add(a);
            a.AssessmentType.Assessments.Add(a);
            a.CreatedByUser.AssessmentsCreated.Add(a);
        }

        foreach (var aq in db.AssessmentQuestionList)
        {
            aq.Assessment = assessments[aq.AssessmentId];
            aq.Question = questions[aq.QuestionId];
            aq.Assessment.AssessmentQuestions.Add(aq);
            aq.Question.AssessmentQuestions.Add(aq);
        }

        foreach (var at in db.AssessmentAttemptList)
        {
            at.Assessment = assessments[at.AssessmentId];
            at.Enrollment = enrollments[at.EnrollmentId];
            at.Assessment.Attempts.Add(at);
            at.Enrollment.AssessmentAttempts.Add(at);
            if (at.GradedByUserId is long gradedBy)
            {
                at.GradedByUser = users[gradedBy];
                at.GradedByUser.AttemptsGraded.Add(at);
            }
        }

        foreach (var ans in db.AttemptAnswerList)
        {
            ans.AssessmentAttempt = attempts[ans.AssessmentAttemptId];
            ans.Question = questions[ans.QuestionId];
            ans.AssessmentAttempt.Answers.Add(ans);
            ans.Question.AttemptAnswers.Add(ans);
            if (ans.SelectedChoiceId is long choiceId)
            {
                ans.SelectedChoice = choices[choiceId];
                ans.SelectedChoice.SelectedInAnswers.Add(ans);
            }
        }

        foreach (var sess in db.AttendanceSessionList)
        {
            sess.Section = sections[sess.SectionId];
            sess.CreatedByUser = users[sess.CreatedByUserId];
            sess.Section.AttendanceSessions.Add(sess);
            sess.CreatedByUser.AttendanceSessionsCreated.Add(sess);
        }

        foreach (var rec in db.AttendanceRecordList)
        {
            rec.AttendanceSession = sessions[rec.AttendanceSessionId];
            rec.Enrollment = enrollments[rec.EnrollmentId];
            rec.AttendanceStatus = attendanceStatuses[rec.AttendanceStatusId];
            rec.RecordedByUser = users[rec.RecordedByUserId];
            rec.AttendanceSession.Records.Add(rec);
            rec.Enrollment.AttendanceRecords.Add(rec);
            rec.AttendanceStatus.Records.Add(rec);
            rec.RecordedByUser.AttendanceRecordsRecorded.Add(rec);
        }

        foreach (var ann in db.AnnouncementList)
        {
            ann.CreatedByUser = users[ann.CreatedByUserId];
            ann.CreatedByUser.AnnouncementsCreated.Add(ann);
            if (ann.SectionId is long sectionId)
            {
                ann.Section = sections[sectionId];
                ann.Section.Announcements.Add(ann);
            }
        }

        foreach (var inv in db.InvoiceList)
        {
            inv.Student = students[inv.StudentId];
            inv.Term = terms[inv.TermId];
            inv.Student.Invoices.Add(inv);
            inv.Term.Invoices.Add(inv);
        }

        foreach (var item in db.InvoiceItemList)
        {
            item.Invoice = invoices[item.InvoiceId];
            item.Invoice.Items.Add(item);
            if (item.EnrollmentId is long enrollmentId)
            {
                item.Enrollment = enrollments[enrollmentId];
                item.Enrollment.InvoiceItems.Add(item);
            }
        }

        foreach (var pay in db.PaymentList)
        {
            pay.Invoice = invoices[pay.InvoiceId];
            pay.PaymentMethod = paymentMethods[pay.PaymentMethodId];
            pay.CreatedByUser = users[pay.CreatedByUserId];
            pay.Invoice.Payments.Add(pay);
            pay.PaymentMethod.Payments.Add(pay);
            pay.CreatedByUser.PaymentsCreated.Add(pay);
        }

        foreach (var log in db.AuditLogList)
        {
            if (log.ActorUserId is long actorId)
            {
                log.ActorUser = users[actorId];
                log.ActorUser.AuditLogs.Add(log);
            }
        }
    }
}
