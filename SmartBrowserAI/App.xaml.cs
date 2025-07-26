using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;

namespace SmartBrowserAI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static Mutex? _mutex;
    private const string MutexName = "SmartBrowserAI_SingleInstance";
    private FloatingToggleWindow? _floatingToggle;
    private MainWindow? _mainWindow;
    public static bool IsShuttingDown { get; private set; } = false;
    private bool _isMainWindowClosed = false;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Check for single instance
        _mutex = new Mutex(true, MutexName, out bool isNewInstance);

        if (!isNewInstance)
        {
            // Another instance is already running
            MessageBox.Show("Smart Browser AI is already running!", "Already Running",
                          MessageBoxButton.OK, MessageBoxImage.Information);

            // Try to bring existing window to front
            BringExistingInstanceToFront();

            // Exit this instance
            Shutdown();
            return;
        }

        base.OnStartup(e);

        // Create main window first
        _mainWindow = new MainWindow();
        MainWindow = _mainWindow;

        // Create and show floating toggle
        _floatingToggle = new FloatingToggleWindow();
        _floatingToggle.SetMainWindow(_mainWindow);
        _floatingToggle.Show();

        // Show main window
        _mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        IsShuttingDown = true;
        _floatingToggle?.Close();
        _mainWindow?.Close();
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void BringExistingInstanceToFront()
    {
        try
        {
            var currentProcess = Process.GetCurrentProcess();
            var processes = Process.GetProcessesByName(currentProcess.ProcessName);

            foreach (var process in processes.Where(p => p.Id != currentProcess.Id))
            {
                // Bring the window to front
                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    ShowWindow(process.MainWindowHandle, 9); // SW_RESTORE
                    SetForegroundWindow(process.MainWindowHandle);
                    break;
                }
            }
        }
        catch
        {
            // Ignore errors in bringing window to front
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    public void ToggleMainWindowVisibility()
    {
        System.Diagnostics.Debug.WriteLine($"App: ToggleMainWindowVisibility called. _mainWindow is null: {_mainWindow == null}, _isMainWindowClosed: {_isMainWindowClosed}");
        
        // // Jika MainWindow sudah ditutup, kita perlu membuat ulang
        // if (_mainWindow == null || _isMainWindowClosed)
        // {
        //     System.Diagnostics.Debug.WriteLine("App: Creating new MainWindow instance");
        //     _mainWindow = new MainWindow();
        //     MainWindow = _mainWindow;
        //     _floatingToggle?.SetMainWindow(_mainWindow);
        //     _isMainWindowClosed = false;
        // }

        try
        {
            if (_mainWindow.WindowState == WindowState.Minimized || !_mainWindow.IsVisible)
            {
                System.Diagnostics.Debug.WriteLine("App: Showing MainWindow");
                _mainWindow.Show();
                _mainWindow.WindowState = WindowState.Normal;
                _mainWindow.Activate();
                _mainWindow.Focus();
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("App: Hiding MainWindow");
                _mainWindow.Hide();
            }
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"App: InvalidOperationException in ToggleMainWindowVisibility: {ex.Message}");
            // Window mungkin sudah ditutup, tandai untuk dibuat ulang pada panggilan berikutnya
            _isMainWindowClosed = true;
            MessageBox.Show("Jendela utama telah ditutup dan akan dibuat ulang saat berikutnya dibutuhkan.", 
                          "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

