namespace NexusCast.Core.Models;

public sealed class ReceiverSettings
{
    public string UxPlayPath { get; set; } = "";
    public string ReceiverName { get; set; } = "NEXUS CAST";
    public string Resolution { get; set; } = "1920x1080";
    public bool StartMinimized { get; set; }
}
