namespace LmsLinq.Models;

public sealed class QuestionChoice
{
    public long Id { get; set; }
    public long QuestionId { get; set; }
    public string ChoiceText { get; set; } = "";
    public bool IsCorrect { get; set; }
    public short SortOrder { get; set; }
}

