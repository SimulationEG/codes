namespace LmsLinq.Models;

public sealed class Role
{
    public short Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public bool IsDeleted { get; set; }

    // Navigations
    public List<UserRole> UserRoles { get; set; } = [];

    public override string ToString() => $"{Code} — {Name}";
}
