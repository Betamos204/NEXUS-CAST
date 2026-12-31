using System.Diagnostics;
using NexusCast.Core.Abstractions;

namespace NexusCast.Engine.UxPlay;

public sealed class UxPlayProcessService : IReceiverService, IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private Process? _process;

    public bool IsRunning => _process is { HasExited: false };

    public event EventHandler<string>? OutputReceived;
    public event EventHandler<bool>? RunningChanged;

    public async Task StartAsync(
        string executablePath,
        string receiverName,
        string resolution,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (IsRunning) return;

            if (string.IsNullOrWhiteSpace(executablePath) || !File.Exists(executablePath))
                throw new FileNotFoundException("Không tìm thấy uxplay.exe. Hãy chọn đúng file executable.", executablePath);

            var startInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                WorkingDirectory = Path.GetDirectoryName(executablePath)!,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            // UxPlay uses -n for the advertised AirPlay receiver name and -s for mirror size.
            startInfo.ArgumentList.Add("-n");
            startInfo.ArgumentList.Add(receiverName);
            startInfo.ArgumentList.Add("-s");
            startInfo.ArgumentList.Add(resolution);

            var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
            process.OutputDataReceived += (_, e) =>
            {
                if (!string.IsNullOrWhiteSpace(e.Data))
                    OutputReceived?.Invoke(this, e.Data);
            };
            process.ErrorDataReceived += (_, e) =>
            {
                if (!string.IsNullOrWhiteSpace(e.Data))
                    OutputReceived?.Invoke(this, "[ERR] " + e.Data);
            };
            process.Exited += (_, _) =>
            {
                RunningChanged?.Invoke(this, false);
                OutputReceived?.Invoke(this, "UxPlay đã dừng. Exit code: " + SafeExitCode(process));
            };

            if (!process.Start())
                throw new InvalidOperationException("Windows không thể khởi chạy UxPlay.");

            _process = process;
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            RunningChanged?.Invoke(this, true);
            OutputReceived?.Invoke(this, $"Đã khởi chạy UxPlay: {receiverName} / {resolution}");
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task StopAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (_process is null) return;

            if (!_process.HasExited)
            {
                _process.Kill(entireProcessTree: true);
                await _process.WaitForExitAsync();
            }

            _process.Dispose();
            _process = null;
            RunningChanged?.Invoke(this, false);
            OutputReceived?.Invoke(this, "Receiver đã dừng.");
        }
        finally
        {
            _gate.Release();
        }
    }

    private static string SafeExitCode(Process process)
    {
        try { return process.ExitCode.ToString(); }
        catch { return "unknown"; }
    }

    public void Dispose()
    {
        try
        {
            if (_process is { HasExited: false })
                _process.Kill(entireProcessTree: true);
        }
        catch { /* best-effort shutdown */ }

        _process?.Dispose();
        _gate.Dispose();
    }
}
