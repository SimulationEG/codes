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
}

