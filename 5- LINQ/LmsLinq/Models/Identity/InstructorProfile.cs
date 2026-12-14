namespace LmsLinq.Models;

public sealed class InstructorProfile
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string EmployeeNumber { get; set; } = "";
    public int DepartmentId { get; set; }
    public DateOnly HireDate { get; set; }
    public string? AcademicTitle { get; set; }
    public string? Biography { get; set; }
    public byte[] RowVersion { get; set; } = [];
}

