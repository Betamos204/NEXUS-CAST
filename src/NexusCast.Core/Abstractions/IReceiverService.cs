namespace NexusCast.Core.Abstractions;

public interface IReceiverService
{
    bool IsRunning { get; }
    event EventHandler<string>? OutputReceived;
    event EventHandler<bool>? RunningChanged;
    Task StartAsync(string executablePath, string receiverName, string resolution, CancellationToken cancellationToken = default);
    Task StopAsync();
}
