using System.Diagnostics;
using System.Windows;
using TouchDisplayMapper.Models;
using TouchDisplayMapper.Services;
using TouchDisplayMapper.Windows;

namespace TouchDisplayMapper;

public partial class MainWindow : Window
{
    private readonly DisplayService _displayService = new();
    private readonly TouchMappingService _touchMappingService = new();
    private IReadOnlyList<DisplayInfo> _displays = [];

    public MainWindow()
    {
        InitializeComponent();
        RefreshDisplays();
    }

    private DisplayInfo? SelectedDisplay => DisplayList.SelectedItem as DisplayInfo;

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshDisplays();
    }

    private async void ShowNumbersButton_Click(object sender, RoutedEventArgs e)
    {
        if (_displays.Count == 0)
        {
            SetStatus("未检测到显示器。");
            return;
        }

        var windows = _displays.Select(display =>
        {
            var window = new DisplayBadgeWindow(display);
            window.Show();
            return window;
        }).ToList();

        await Task.Delay(TimeSpan.FromSeconds(4));
        foreach (var window in windows)
        {
            window.Close();
        }
    }

    private async void StartMappingButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDisplay is null)
        {
            SetStatus("请先选择目标触摸屏。");
            return;
        }

        if (!int.TryParse(SkipCountBox.Text.Trim(), out var skipCount) || skipCount < 0)
        {
            SetStatus("自动跳过屏幕数必须是大于或等于 0 的整数。");
            return;
        }

        SetButtonsEnabled(false);
        try
        {
            var progress = new Progress<string>(SetStatus);
            await _touchMappingService.StartMappingAsync(skipCount, progress, CancellationToken.None);
        }
        catch (Exception ex)
        {
            SetStatus($"启动映射失败：{ex.Message}");
        }
        finally
        {
            SetButtonsEnabled(true);
        }
    }

    private void VerifyButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedDisplay is null)
        {
            SetStatus("请先选择目标触摸屏。");
            return;
        }

        var window = new TouchVerificationWindow(SelectedDisplay);
        window.Show();
        window.Activate();
    }

    private void OpenTabletSettingsButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "control.exe",
                Arguments = "/name Microsoft.TabletPCSettings",
                UseShellExecute = true
            });
            SetStatus("已打开平板电脑设置。");
        }
        catch (Exception ex)
        {
            SetStatus($"打开设置失败：{ex.Message}");
        }
    }

    private void DisplayList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (SelectedDisplay is null)
        {
            return;
        }

        SkipCountBox.Text = SelectedDisplay.SuggestedSkipCount.ToString();
        SetStatus($"已选择屏幕 {SelectedDisplay.Number}。确认它是触摸屏后点击“开始映射”。");
    }

    private void RefreshDisplays()
    {
        _displays = _displayService.GetDisplays();
        DisplayList.ItemsSource = _displays;

        if (_displays.Count > 0)
        {
            DisplayList.SelectedIndex = 0;
            SetStatus($"检测到 {_displays.Count} 个显示器。可先点击“显示编号”确认物理屏幕。");
        }
        else
        {
            SkipCountBox.Text = "0";
            SetStatus("未检测到显示器。");
        }
    }

    private void SetButtonsEnabled(bool enabled)
    {
        RefreshButton.IsEnabled = enabled;
        ShowNumbersButton.IsEnabled = enabled;
        StartMappingButton.IsEnabled = enabled;
        VerifyButton.IsEnabled = enabled;
        OpenTabletSettingsButton.IsEnabled = enabled;
        DisplayList.IsEnabled = enabled;
        SkipCountBox.IsEnabled = enabled;
    }

    private void SetStatus(string message)
    {
        StatusText.Text = message;
    }
}
