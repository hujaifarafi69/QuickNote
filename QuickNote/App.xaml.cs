using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace QuickNote;

public partial class App : Application
{
    private const int HOTKEY_ID = 9000;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();

        var helper = new WindowInteropHelper(mainWindow);
        var hwnd = helper.Handle;

        const uint MOD_CONTROL = 0x0002;
        const uint MOD_ALT = 0x0001;
        const uint VK_N = 0x4E;

        RegisterHotKey(hwnd, HOTKEY_ID, MOD_CONTROL | MOD_ALT, VK_N);

        var source = HwndSource.FromHwnd(hwnd);
        source!.AddHook(HwndHook);

        void ToggleWindow()
        {
            if (mainWindow.Visibility == Visibility.Visible)
                mainWindow.Hide();
            else
            {
                mainWindow.Show();
                mainWindow.Activate();
            }
        }

        IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_HOTKEY = 0x0312;
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                ToggleWindow();
                handled = true;
            }
            return IntPtr.Zero;
        }

        Exit += (_, _) => UnregisterHotKey(hwnd, HOTKEY_ID);
    }
}
