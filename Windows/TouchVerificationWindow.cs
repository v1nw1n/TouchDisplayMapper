using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using TouchDisplayMapper.Models;
using MediaBrushes = System.Windows.Media.Brushes;

namespace TouchDisplayMapper.Windows;

public sealed class TouchVerificationWindow : Window
{
    private readonly Canvas _canvas = new();
    private readonly TextBlock _statusText = new();

    public TouchVerificationWindow(DisplayInfo display)
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        Background = MediaBrushes.White;
        Left = display.Bounds.Left;
        Top = display.Bounds.Top;
        Width = display.Bounds.Width;
        Height = display.Bounds.Height;
        Cursor = System.Windows.Input.Cursors.Cross;

        var root = new Grid();
        root.Children.Add(_canvas);
        root.Children.Add(BuildHeader(display));
        Content = root;

        MouseDown += (_, args) => MarkPoint(args.GetPosition(_canvas), "收到点击/触摸输入");
        TouchDown += (_, args) =>
        {
            MarkPoint(args.GetTouchPoint(_canvas).Position, "收到触摸输入");
            args.Handled = true;
        };
        KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape)
            {
                Close();
            }
        };
    }

    private Border BuildHeader(DisplayInfo display)
    {
        _statusText.Text = "请触摸这个屏幕。若触摸点出现在这里，映射正确。按 Esc 关闭。";
        _statusText.FontSize = 24;
        _statusText.Foreground = MediaBrushes.White;
        _statusText.TextWrapping = TextWrapping.Wrap;

        return new Border
        {
            VerticalAlignment = VerticalAlignment.Top,
            Background = MediaBrushes.Black,
            Padding = new Thickness(24),
            Child = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = $"触摸验证 - 屏幕 {display.Number}",
                        FontSize = 34,
                        FontWeight = FontWeights.Bold,
                        Foreground = MediaBrushes.White
                    },
                    _statusText
                }
            }
        };
    }

    private void MarkPoint(System.Windows.Point point, string message)
    {
        _canvas.Children.Clear();

        var marker = new Ellipse
        {
            Width = 72,
            Height = 72,
            Fill = MediaBrushes.LimeGreen,
            Stroke = MediaBrushes.Black,
            StrokeThickness = 3
        };

        Canvas.SetLeft(marker, point.X - marker.Width / 2);
        Canvas.SetTop(marker, point.Y - marker.Height / 2);
        _canvas.Children.Add(marker);

        _statusText.Text = $"{message}：X={point.X:0}, Y={point.Y:0}。按 Esc 关闭。";
    }
}
