using System.Diagnostics;

namespace NexusCast.Engine.Usb;

/// <summary>
/// Best-effort discovery of Apple mobile devices exposed by the Windows USB PnP stack.
/// A detected PnP device is NOT proof that a video transport or screen stream is available.
/// </summary>
public sealed class UsbDeviceDiscoveryService
{
    public async Task<IReadOnlyList<string>> FindAppleUsbDevicesAsync(CancellationToken cancellationToken = default)
    {
        if (!OperatingSystem.IsWindows())
            return Array.Empty<string>();

        const string script = "Get-PnpDevice -PresentOnly -ErrorAction SilentlyContinue | " +
            "Where-Object { $_.InstanceId -like 'USB*' -and " +
            "($_.FriendlyName -match 'Apple|iPad|iPhone|Apple Mobile Device') } | " +
            "Select-Object -ExpandProperty FriendlyName -Unique";

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"" + script + "\"",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();
        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch { }
            if (cancellationToken.IsCancellationRequested) throw;
            return Array.Empty<string>();
        }

        var output = await outputTask;
        _ = await errorTask;
        return output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
