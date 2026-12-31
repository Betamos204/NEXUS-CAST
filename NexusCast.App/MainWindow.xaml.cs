using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using NexusCast.Core.Models;
using NexusCast.Engine.UxPlay;
using NexusCast.Engine.Usb;
using NexusCast.Infrastructure.Settings;

namespace NexusCast.App;

public partial class MainWindow : Window
{
    private readonly UxPlayProcessService _receiver = new();
    private readonly SettingsStore _settingsStore = new();
    private readonly UsbDeviceDiscoveryService _usbDiscovery = new();

    public string StatusText { get; private set; } = "● OFFLINE";
    public string ReceiverState { get; private set; } = "STOPPED";
    public string ConnectionState { get; private set; } = "WAITING";
    public string Resolution { get; private set; } = "1920×1080";

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        _receiver.OutputReceived += (_, line) => Dispatcher.Invoke(() => AppendLog(line));
        _receiver.RunningChanged += (_, running) => Dispatcher.Invoke(() => UpdateStatus(running));
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var settings = await _settingsStore.LoadAsync();
        UxPlayPathBox.Text = settings.UxPlayPath;
        ReceiverNameBox.Text = settings.ReceiverName;
        SelectResolution(settings.Resolution);
        AppendLog("NEXUS CAST 0.1 initialized.");
        AppendLog("Chọn đường dẫn uxplay.exe, lưu cấu hình rồi nhấn Start Receiver.");
        AppendLog("USB-C: nhấn Detect iPad để kiểm tra thiết bị Apple trong Windows Device Manager.");
        await DetectUsbDevicesAsync(silent: true);
    }

    private async void Start_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await SaveSettingsAsync();
            var resolution = SelectedResolution();
            await _receiver.StartAsync(UxPlayPathBox.Text.Trim(), ReceiverNameBox.Text.Trim(), resolution);
        }
        catch (Exception ex)
        {
            AppendLog("[ERROR] " + ex.Message);
            MessageBox.Show(ex.Message, "NEXUS CAST", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void Stop_Click(object sender, RoutedEventArgs e)
    {
        try { await _receiver.StopAsync(); }
        catch (Exception ex) { AppendLog("[ERROR] " + ex.Message); }
    }

    private async void Restart_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _receiver.StopAsync();
            await Task.Delay(400);
            await SaveSettingsAsync();
            await _receiver.StartAsync(UxPlayPathBox.Text.Trim(), ReceiverNameBox.Text.Trim(), SelectedResolution());
        }
        catch (Exception ex)
        {
            AppendLog("[ERROR] " + ex.Message);
            MessageBox.Show(ex.Message, "NEXUS CAST", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void DetectUsb_Click(object sender, RoutedEventArgs e)
    {
        await DetectUsbDevicesAsync(silent: false);
    }

    private async Task DetectUsbDevicesAsync(bool silent)
    {
        UsbBadge.Text = "SCANNING";
        UsbDeviceText.Text = "Checking Windows USB devices...";
        try
        {
            var devices = await _usbDiscovery.FindAppleUsbDevicesAsync();
            if (devices.Count == 0)
            {
                UsbBadge.Text = "NOT DETECTED";
                UsbDeviceText.Text = "No Apple USB device detected.";
                if (!silent) AppendLog("USB scan: chưa thấy thiết bị Apple/iPad trong danh sách USB PnP của Windows.");
                return;
            }

            UsbBadge.Text = "DEVICE FOUND";
            UsbDeviceText.Text = string.Join(", ", devices);
            AppendLog("USB PnP device detected: " + string.Join("; ", devices));
            AppendLog("Lưu ý: phát hiện USB không đồng nghĩa đã có luồng màn hình.");
        }
        catch (Exception ex)
        {
            UsbBadge.Text = "SCAN ERROR";
            UsbDeviceText.Text = "Could not query Windows USB devices.";
            AppendLog("[USB ERROR] " + ex.Message);
        }
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select UxPlay executable",
            Filter = "UxPlay executable (uxplay.exe)|uxplay.exe|Executable files (*.exe)|*.exe"
        };
        if (dialog.ShowDialog() == true)
            UxPlayPathBox.Text = dialog.FileName;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await SaveSettingsAsync();
            AppendLog("Configuration saved.");
            MessageBox.Show("Đã lưu cấu hình.", "NEXUS CAST", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "NEXUS CAST"); }
    }

    private async Task SaveSettingsAsync()
    {
        var settings = new ReceiverSettings
        {
            UxPlayPath = UxPlayPathBox.Text.Trim(),
            ReceiverName = string.IsNullOrWhiteSpace(ReceiverNameBox.Text) ? "NEXUS CAST" : ReceiverNameBox.Text.Trim(),
            Resolution = SelectedResolution()
        };
        await _settingsStore.SaveAsync(settings);
    }

    private string SelectedResolution()
        => (ResolutionBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "1920x1080";

    private void SelectResolution(string resolution)
    {
        ResolutionBox.SelectedIndex = resolution == "1280x720" ? 1 : 0;
    }

    private void UpdateStatus(bool running)
    {
        StatusText = running ? "● RECEIVER ONLINE" : "● OFFLINE";
        ReceiverState = running ? "RUNNING" : "STOPPED";
        ConnectionState = running ? "ADVERTISING" : "WAITING";
        Resolution = SelectedResolution().Replace("x", "×");
        DataContext = null;
        DataContext = this;
    }

    private void AppendLog(string message)
    {
        LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        LogBox.ScrollToEnd();
    }

    private async void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        try { await _receiver.StopAsync(); }
        catch { /* app is closing */ }
        _receiver.Dispose();
    }
}
