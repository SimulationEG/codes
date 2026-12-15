namespace LmsLinq.Models;

public sealed class UserRole
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public short RoleId { get; set; }
    public DateTime AssignedAtUtc { get; set; }
    public long? AssignedByUserId { get; set; }
    public bool IsDeleted { get; set; }

    // Navigations
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
    public User? AssignedByUser { get; set; }

    public override string ToString() => $"UserRole User={UserId} Role={RoleId}";
}
