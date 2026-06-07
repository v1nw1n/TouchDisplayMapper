using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TouchDisplayMapper.Models;
using MediaBrushes = System.Windows.Media.Brushes;
using MediaColor = System.Windows.Media.Color;

namespace TouchDisplayMapper.Windows;

public sealed class DisplayBadgeWindow : Window
{
    public DisplayBadgeWindow(DisplayInfo display)
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        Topmost = true;
        AllowsTransparency = true;
        Background = new SolidColorBrush(MediaColor.FromArgb(190, 0, 0, 0));
        Left = display.Bounds.Left;
        Top = display.Bounds.Top;
        Width = display.Bounds.Width;
        Height = display.Bounds.Height;

        Content = new Grid
        {
            Children =
            {
                new Border
                {
                    Width = 420,
                    Height = 220,
                    CornerRadius = new CornerRadius(8),
                    Background = MediaBrushes.White,
                    BorderBrush = MediaBrushes.DodgerBlue,
                    BorderThickness = new Thickness(4),
                    Child = new StackPanel
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        Children =
                        {
                            new TextBlock
                            {
                                Text = display.Number.ToString(),
                                FontSize = 92,
                                FontWeight = FontWeights.Bold,
                                Foreground = MediaBrushes.Black,
                                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                                TextAlignment = TextAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = display.IsPrimary ? "主屏幕" : "扩展屏幕",
                                FontSize = 24,
                                Foreground = MediaBrushes.Black,
                                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = $"{display.SizeText}  {display.PositionText}",
                                FontSize = 18,
                                Foreground = MediaBrushes.DimGray,
                                HorizontalAlignment = System.Windows.HorizontalAlignment.Center
                            }
                        }
                    }
                }
            }
        };
    }
}
