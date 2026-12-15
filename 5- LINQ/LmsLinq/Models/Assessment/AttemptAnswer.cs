namespace LmsLinq.Models;

public sealed class AttemptAnswer
{
    public long Id { get; set; }
    public long AssessmentAttemptId { get; set; }
    public long QuestionId { get; set; }
    public long? SelectedChoiceId { get; set; }
    public string? AnswerText { get; set; }
    public decimal? AwardedPoints { get; set; }
    public string? Feedback { get; set; }
    public DateTime AnsweredAtUtc { get; set; }

    // Navigations
    public AssessmentAttempt AssessmentAttempt { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public QuestionChoice? SelectedChoice { get; set; }

    public override string ToString() => $"Answer Attempt={AssessmentAttemptId} Q={QuestionId} Points={AwardedPoints}";
}
