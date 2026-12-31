namespace NexusCast.Core.Models;

public sealed record ReceiverStatus(
    bool IsRunning,
    string State,
    string Detail,
    DateTimeOffset UpdatedAt);
