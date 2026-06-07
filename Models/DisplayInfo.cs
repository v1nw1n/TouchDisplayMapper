using System.Drawing;

namespace TouchDisplayMapper.Models;

public sealed class DisplayInfo
{
    public required int Number { get; init; }

    public required string DeviceName { get; init; }

    public required Rectangle Bounds { get; init; }

    public required Rectangle WorkingArea { get; init; }

    public required bool IsPrimary { get; init; }

    public int SuggestedSkipCount => Math.Max(0, Number - 1);

    public string SizeText => $"{Bounds.Width} x {Bounds.Height}";

    public string PositionText => $"X={Bounds.X}, Y={Bounds.Y}";

    public override string ToString()
    {
        var primary = IsPrimary ? " 主屏" : string.Empty;
        return $"屏幕 {Number}{primary} | {DeviceName} | {SizeText} | {PositionText}";
    }
}
