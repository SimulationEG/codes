using LmsLinq.Models;

namespace LmsLinq.Data;

public static partial class LmsSeeder
{
    private static void SeedAssessments(LmsDb db, Random rng, DateTime now)
    {
        long questionId = 1, choiceId = 1, assessmentId = 1, aqId = 1, attemptId = 1, answerId = 1;

        // Rich question bank per course (for many different quizzes)
        foreach (var course in db.CourseList)
        {
            var creator = db.InstructorList.FirstOrDefault(i => i.DepartmentId == course.DepartmentId)?.UserId
                          ?? db.InstructorList[0].UserId;

            for (var q = 0; q < 24; q++)
            {
                var bank = QuestionBank[q % QuestionBank.Length];
                var prompt = $"[{course.Code}] {bank.Prompt} (item {q + 1})";
                var question = new Question
                {
                    Id = questionId++,
                    CourseId = course.Id,
                    Prompt = prompt,
                    Explanation = "Review the related module notes and worked examples.",
                    DefaultPoints = q % 5 == 0 ? 10 : 5,
                    IsActive = true,
                    CreatedByUserId = creator,
                    CreatedAtUtc = now.AddDays(-120 + q),
                    QuestionType = (byte)(q % 7 == 0 ? 2 : 1)
                };
                db.QuestionList.Add(question);

                for (var c = 0; c < bank.Choices.Length; c++)
                {
                    db.QuestionChoiceList.Add(new QuestionChoice
                    {
                        Id = choiceId++,
                        QuestionId = question.Id,
                        ChoiceText = bank.Choices[c],
                        IsCorrect = c == bank.CorrectIndex,
                        SortOrder = (short)(c + 1)
                    });
                }
            }
        }

        var questionsByCourse = db.QuestionList.GroupBy(q => q.CourseId).ToDictionary(g => g.Key, g => g.ToList());
        var choicesByQuestion = db.QuestionChoiceList.GroupBy(c => c.QuestionId).ToDictionary(g => g.Key, g => g.ToList());
        var instructorUserByInstructorId = db.InstructorList.ToDictionary(i => i.Id, i => i.UserId);
        var primaryBySection = db.SectionInstructorList.Where(si => si.IsPrimary).ToDictionary(si => si.SectionId);
        var enrollmentsBySection = db.EnrollmentList
            .Where(e => e.EnrollmentStatusId is 1 or 2 or 5)
            .GroupBy(e => e.SectionId)
            .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var section in db.SectionList)
        {
            if (!questionsByCourse.TryGetValue(section.CourseId, out var courseQuestions) || courseQuestions.Count == 0)
                continue;

            var primary = primaryBySection[section.Id];
            var instUserId = instructorUserByInstructorId[primary.InstructorId];
            enrollmentsBySection.TryGetValue(section.Id, out var enrollments);
            enrollments ??= [];

            // Recent terms: many varied quizzes. Older terms: lighter catalog.
            var plans = new List<(byte TypeId, string Title, int QuestionCount, short Duration)>
            {
                (2, $"Midterm — {section.SectionCode}", 10, 90),
                (3, $"Final Exam — {section.SectionCode}", 12, 120),
                (4, $"Assignment 1 — {section.SectionCode}", 5, 0),
                (5, $"Term Project — {section.SectionCode}", 4, 0)
            };

            var quizCount = section.TermId >= 5 ? 10 : 3;
            for (var qi = 1; qi <= quizCount; qi++)
            {
                var theme = QuizThemes[qi % QuizThemes.Length];
                plans.Add((1, string.Format(theme, qi) + $" ({section.SectionCode})", 5 + (qi % 4), (short)(15 + qi)));
            }

            if (section.TermId >= 5)
            {
                plans.Add((4, $"Assignment 2 — {section.SectionCode}", 5, 0));
                plans.Add((6, $"Lab Quiz A — {section.SectionCode}", 5, 25));
                plans.Add((6, $"Lab Quiz B — {section.SectionCode}", 5, 25));
                plans.Add((7, $"Oral Checkpoint — {section.SectionCode}", 4, 20));
            }

            var writeAttempts = section.TermId >= 5;

            foreach (var plan in plans)
            {
                var type = db.AssessmentTypeList.First(t => t.Id == plan.TypeId);
                var picked = courseQuestions.OrderBy(_ => rng.Next()).Take(Math.Min(plan.QuestionCount, courseQuestions.Count)).ToList();
                var maxScore = picked.Sum(q => q.DefaultPoints);

                var assessment = new Assessment
                {
                    Id = assessmentId++,
                    SectionId = section.Id,
                    AssessmentTypeId = plan.TypeId,
                    Title = plan.Title,
                    Instructions = plan.TypeId == 1
                        ? "Timed quiz. One question at a time. No external materials."
                        : "Follow department assessment policy. Academic integrity applies.",
                    MaximumScore = maxScore,
                    WeightPercent = type.DefaultWeightPercent ?? 5,
                    MaximumAttempts = type.DefaultMaximumAttempts,
                    DurationMinutes = plan.Duration == 0 ? null : plan.Duration,
                    AvailableFromUtc = now.AddDays(-60),
                    AvailableUntilUtc = now.AddDays(45),
                    IsPublished = true,
                    CreatedByUserId = instUserId,
                    CreatedAtUtc = now.AddDays(-55)
                };
                db.AssessmentsList.Add(assessment);

                short sort = 1;
                var linked = new List<AssessmentQuestion>();
                foreach (var q in picked)
                {
                    var aq = new AssessmentQuestion
                    {
                        Id = aqId++,
                        AssessmentId = assessment.Id,
                        QuestionId = q.Id,
                        Points = q.DefaultPoints,
                        SortOrder = sort++
                    };
                    linked.Add(aq);
                    db.AssessmentQuestionList.Add(aq);
                }

                if (!writeAttempts)
                    continue;

                var attemptRate = plan.TypeId == 1 ? 0.7 : plan.TypeId is 2 or 3 ? 0.65 : 0.4;
                var enrollmentSample = enrollments.OrderBy(_ => rng.Next()).Take(Math.Min(enrollments.Count, 22)).ToList();
                foreach (var enrollment in enrollmentSample)
                {
                    if (rng.NextDouble() > attemptRate)
                        continue;

                    var attempts = plan.TypeId == 1 && rng.NextDouble() < 0.2 ? 2 : 1;
                    for (byte n = 1; n <= attempts; n++)
                    {
                        var score = Math.Round((decimal)rng.NextDouble() * assessment.MaximumScore, 2);
                        var started = now.AddDays(-rng.Next(1, 50)).AddMinutes(-rng.Next(0, 300));
                        var attempt = new AssessmentAttempt
                        {
                            Id = attemptId++,
                            AssessmentId = assessment.Id,
                            EnrollmentId = enrollment.Id,
                            AttemptNumber = n,
                            StartedAtUtc = started,
                            SubmittedAtUtc = started.AddMinutes(rng.Next(8, Math.Max(9, plan.Duration == 0 ? 60 : plan.Duration))),
                            GradedAtUtc = started.AddHours(rng.Next(1, 48)),
                            Score = score,
                            GradedByUserId = instUserId,
                            Status = 3
                        };
                        db.AssessmentAttemptList.Add(attempt);

                        foreach (var aq in linked)
                        {
                            if (!choicesByQuestion.TryGetValue(aq.QuestionId, out var choices) || choices.Count == 0)
                                continue;
                            var selected = choices[rng.Next(choices.Count)];
                            db.AttemptAnswerList.Add(new AttemptAnswer
                            {
                                Id = answerId++,
                                AssessmentAttemptId = attempt.Id,
                                QuestionId = aq.QuestionId,
                                SelectedChoiceId = selected.Id,
                                AwardedPoints = selected.IsCorrect ? aq.Points : 0,
                                Feedback = selected.IsCorrect ? "Correct" : "Review the related lesson.",
                                AnsweredAtUtc = started.AddMinutes(rng.Next(1, 40))
                            });
                        }
                    }
                }
            }
        }
    }
}
