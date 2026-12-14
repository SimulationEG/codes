namespace LmsLinq.Models;

public sealed class UserRole
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public short RoleId { get; set; }
    public DateTime AssignedAtUtc { get; set; }
    public long? AssignedByUserId { get; set; }
    public bool IsDeleted { get; set; }
}

