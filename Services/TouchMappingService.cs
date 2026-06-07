using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace TouchDisplayMapper.Services;

public sealed class TouchMappingService
{
    private const int InputKeyboard = 1;
    private const ushort KeyEventFKeyUp = 0x0002;
    private const ushort VirtualKeyReturn = 0x0D;

    public async Task StartMappingAsync(int skipCount, IProgress<string> progress, CancellationToken cancellationToken)
    {
        if (skipCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skipCount), "Skip count cannot be negative.");
        }

        var toolPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "MultiDigiMon.exe");
        if (!File.Exists(toolPath))
        {
            throw new FileNotFoundException("Windows touch display setup tool was not found.", toolPath);
        }

        progress.Report("正在打开 Windows 触摸屏设置向导...");
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = toolPath,
            UseShellExecute = true
        });

        await Task.Delay(TimeSpan.FromMilliseconds(1800), cancellationToken);

        for (var i = 0; i < skipCount; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            progress.Report($"正在跳过第 {i + 1} 个非目标屏幕...");
            SendEnterKey();
            await Task.Delay(TimeSpan.FromMilliseconds(750), cancellationToken);
        }

        progress.Report("请在目标触摸屏上点一下。完成后可回到本工具进行验证。");
    }

    private static void SendEnterKey()
    {
        var inputs = new[]
        {
            CreateKeyboardInput(VirtualKeyReturn, 0),
            CreateKeyboardInput(VirtualKeyReturn, KeyEventFKeyUp)
        };

        var sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<Input>());
        if (sent != inputs.Length)
        {
            throw new InvalidOperationException($"SendInput failed. Win32Error={Marshal.GetLastWin32Error()}");
        }
    }

    private static Input CreateKeyboardInput(ushort virtualKey, ushort flags)
    {
        return new Input
        {
            Type = InputKeyboard,
            Union = new InputUnion
            {
                KeyboardInput = new KeyboardInput
                {
                    VirtualKey = virtualKey,
                    ScanCode = 0,
                    Flags = flags,
                    Time = 0,
                    ExtraInfo = UIntPtr.Zero
                }
            }
        };
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint inputCount, Input[] inputs, int inputSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct Input
    {
        public int Type;
        public InputUnion Union;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public MouseInput MouseInput;

        [FieldOffset(0)]
        public KeyboardInput KeyboardInput;

        [FieldOffset(0)]
        public HardwareInput HardwareInput;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public ushort VirtualKey;
        public ushort ScanCode;
        public ushort Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseInput
    {
        public int X;
        public int Y;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HardwareInput
    {
        public uint Message;
        public ushort ParamL;
        public ushort ParamH;
    }
}
