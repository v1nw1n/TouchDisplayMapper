namespace TouchDisplayMapper;

public partial class App : System.Windows.Application
{
    private const string MutexName = @"Global\TouchDisplayMapper.SingleInstance";
    private System.Threading.Mutex? _singleInstanceMutex;

    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        _singleInstanceMutex = new System.Threading.Mutex(true, MutexName, out var createdNew);
        if (!createdNew)
        {
            System.Windows.MessageBox.Show(
                "\u89e6\u6478\u5c4f\u6620\u5c04\u4fee\u590d\u5de5\u5177\u5df2\u7ecf\u5728\u8fd0\u884c\u3002\u8bf7\u5148\u5173\u95ed\u5df2\u6709\u7a97\u53e3\uff0c\u518d\u91cd\u65b0\u542f\u52a8\u3002",
                "\u7a0b\u5e8f\u5df2\u5728\u8fd0\u884c",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
            Shutdown();
            return;
        }

        base.OnStartup(e);
    }

    protected override void OnExit(System.Windows.ExitEventArgs e)
    {
        _singleInstanceMutex?.ReleaseMutex();
        _singleInstanceMutex?.Dispose();
        base.OnExit(e);
    }
}
