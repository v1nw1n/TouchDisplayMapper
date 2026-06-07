using System.Windows.Forms;
using TouchDisplayMapper.Models;

namespace TouchDisplayMapper.Services;

public sealed class DisplayService
{
    public IReadOnlyList<DisplayInfo> GetDisplays()
    {
        return Screen.AllScreens
            .Select((screen, index) => new DisplayInfo
            {
                Number = index + 1,
                DeviceName = screen.DeviceName,
                Bounds = screen.Bounds,
                WorkingArea = screen.WorkingArea,
                IsPrimary = screen.Primary
            })
            .ToList();
    }
}
