namespace LmsLinq.Models;

public sealed class ProgramMembership
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    public int ProgramId { get; set; }
    public DateTime JoinedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EndedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}

