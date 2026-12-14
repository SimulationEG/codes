namespace LmsLinq.Models;

public sealed class AcademicTerm
{
    public int Id { get; set; }
    public short AcademicYear { get; set; }
    public string TermCode { get; set; } = "";
    public string Name { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public DateOnly RegistrationStartDate { get; set; }
    public DateOnly RegistrationEndDate { get; set; }
    public byte Status { get; set; }
}

