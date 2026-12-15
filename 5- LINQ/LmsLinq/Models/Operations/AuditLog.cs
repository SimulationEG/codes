namespace LmsLinq.Models;

public sealed class AuditLog
{
    public long Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public long? ActorUserId { get; set; }
    public string ActionCode { get; set; } = "";
    public string EntitySchema { get; set; } = "";
    public string EntityName { get; set; } = "";
    public string EntityKey { get; set; } = "";
    public Guid? CorrelationId { get; set; }
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? ClientIpAddress { get; set; }

    // Navigations
    public User? ActorUser { get; set; }

    public override string ToString() => $"{OccurredAtUtc:u} {ActionCode} {EntitySchema}.{EntityName}#{EntityKey}";
}
