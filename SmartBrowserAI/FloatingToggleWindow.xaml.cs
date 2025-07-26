using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace SmartBrowserAI;

public partial class FloatingToggleWindow : Window
{
    private MainWindow? _mainWindow;
    private bool _isDragging = false;
    private Point _lastPosition;

    public FloatingToggleWindow()
    {
        InitializeComponent();
        LoadPosition();

        // Position at bottom-right corner by default
        if (Left == 0 && Top == 0)
        {
            Left = SystemParameters.PrimaryScreenWidth - Width - 60;
            Top = SystemParameters.PrimaryScreenHeight - Height - 120;
        }

        // Ensure window stays on top and is visible
        this.Topmost = true;
        this.ShowActivated = false; // Don't steal focus when shown
        this.Activated += (s, e) => this.Topmost = true;
        this.Deactivated += (s, e) => this.Topmost = true;

        // Debug: Ensure window is visible
        this.Loaded += (s, e) => {
            this.Visibility = Visibility.Visible;
            this.Show();
        };
    }

    public void SetMainWindow(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        // Debug: Verify the reference is set
        System.Diagnostics.Debug.WriteLine($"FloatingToggleWindow: MainWindow reference set. IsNull: {_mainWindow == null}");
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isDragging = true;
        _lastPosition = e.GetPosition(this);
        this.CaptureMouse();
        this.MouseMove += Window_MouseMove;
        this.MouseLeftButtonUp += Window_MouseLeftButtonUp;
    }

    private void Window_MouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging && e.LeftButton == MouseButtonState.Pressed)
        {
            var currentPosition = e.GetPosition(this);
            var deltaX = currentPosition.X - _lastPosition.X;
            var deltaY = currentPosition.Y - _lastPosition.Y;

            Left += deltaX;
            Top += deltaY;

            // Keep within screen bounds
            if (Left < 0) Left = 0;
            if (Top < 0) Top = 0;
            if (Left + Width > SystemParameters.PrimaryScreenWidth)
                Left = SystemParameters.PrimaryScreenWidth - Width;
            if (Top + Height > SystemParameters.PrimaryScreenHeight)
                Top = SystemParameters.PrimaryScreenHeight - Height;
        }
    }

    private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_isDragging)
        {
            _isDragging = false;
            this.ReleaseMouseCapture();
            this.MouseMove -= Window_MouseMove;
            this.MouseLeftButtonUp -= Window_MouseLeftButtonUp;
            SavePosition();
        }
        else
        {
            // If not dragging, treat as a click to toggle main window
            // ToggleMainWindow();
        }
    }

    private void Window_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
    {
        ToggleMainWindow();
    }

    private void ToggleMainWindow()
    {
        System.Diagnostics.Debug.WriteLine($"FloatingToggleWindow: ToggleMainWindow called. _mainWindow is null: {_mainWindow == null}");

        // Call the central toggle method in App.xaml.cs
        (Application.Current as App)?.ToggleMainWindowVisibility();


    }

    private void RefreshCurrentPage()
    {
        if (_mainWindow == null) return;

        try
        {
            // Ensure main window is visible first
            if (_mainWindow.WindowState == WindowState.Minimized || !_mainWindow.IsVisible)
            {
                _mainWindow.Show();
                _mainWindow.WindowState = WindowState.Normal;
                _mainWindow.Activate();
            }

            // Call refresh method on main window
            _mainWindow.RefreshWebView();
        }
        catch (InvalidOperationException)
        {
            // Window was closed, but we should not create a new one here
            MessageBox.Show("Main window was closed. Cannot refresh.",
                          "Window Closed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void SavePosition()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\SmartBrowserAI");
            key.SetValue("FAB_Left", Left);
            key.SetValue("FAB_Top", Top);
        }
        catch
        {
            // Ignore registry errors
        }
    }

    private void LoadPosition()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\SmartBrowserAI");
            if (key != null)
            {
                var left = key.GetValue("FAB_Left");
                var top = key.GetValue("FAB_Top");
                
                if (left != null && top != null)
                {
                    Left = Convert.ToDouble(left);
                    Top = Convert.ToDouble(top);
                }
            }
        }
        catch
        {
            // Ignore registry errors
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        SavePosition();
        base.OnClosed(e);
    }
}
