namespace LmsLinq.Models;

public sealed class Question
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public string Prompt { get; set; } = "";
    public string? Explanation { get; set; }
    public decimal DefaultPoints { get; set; }
    public bool IsActive { get; set; } = true;
    public long CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte QuestionType { get; set; }

    // Navigations
    public Course Course { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public List<QuestionChoice> Choices { get; set; } = [];
    public List<AssessmentQuestion> AssessmentQuestions { get; set; } = [];
    public List<AttemptAnswer> AttemptAnswers { get; set; } = [];

    public override string ToString() => $"Q{Id}: {(Prompt.Length > 60 ? Prompt[..60] + "…" : Prompt)}";
}
