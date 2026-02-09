using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using QuickNote.Models;

namespace QuickNote;

public partial class MainWindow : Window
{
    private readonly string appFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QuickNote");
    private readonly string noteFile;
    private readonly string stateFile;
    private readonly DispatcherTimer autosaveTimer;

    public MainWindow()
    {
        InitializeComponent();

        noteFile = Path.Combine(appFolder, "note.txt");
        stateFile = Path.Combine(appFolder, "state.json");

        Directory.CreateDirectory(appFolder);

        LoadNote();
        LoadScrollState();

        autosaveTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        autosaveTimer.Tick += (_, _) => SaveNote();
        autosaveTimer.Start();

        Closing += (_, _) =>
        {
            SaveNote();
            SaveScrollState();
        };
    }

    private void LoadNote()
    {
        if (File.Exists(noteFile))
            Editor.Text = File.ReadAllText(noteFile);
    }

    private void SaveNote()
    {
        File.WriteAllText(noteFile, Editor.Text);
    }

    private void LoadScrollState()
    {
        if (File.Exists(stateFile))
        {
            try
            {
                var json = File.ReadAllText(stateFile);
                var state = JsonSerializer.Deserialize<AppState>(json);
                if (state != null)
                    Scroller.ScrollToVerticalOffset(state.ScrollOffset);
            }
            catch { }
        }
    }

    private void SaveScrollState()
    {
        var state = new AppState { ScrollOffset = Scroller.VerticalOffset };
        File.WriteAllText(stateFile, JsonSerializer.Serialize(state));
    }

    // FIXED: Custom drag for top bar
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }
}
