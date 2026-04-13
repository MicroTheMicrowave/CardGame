#undef DEBUG_HISTORY_FILLRAND

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CardGame.Resources;
using CardGame.Views;
using CardGame.Windows;

namespace CardGame.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        readonly Dictionary<string, UserControl> Views = new Dictionary<string, UserControl>();
        readonly public string appdataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\MicrowaveCardGame\\";
        readonly public Dictionary<string, string> folders;
        public MediaPlayer? music;
        private bool musicReady = false;
        public MainWindow()
        {
            // DEBUG ZONE
#if DEBUG_HISTORY_FILLRAND
            List<CardGame.GameLogEntry> temp = new List<CardGame.GameLogEntry>();
            Random rand = new();
            for(int i = 0; i < 20; i++)
            {
                temp.Add(new GameLogEntry("Solitaire", new TimeSpan(rand.Next()), rand.Next(), rand.Next()));
            }
            GameHistory.Save(appdataPath + "History\\gamehistory.log", temp);
#endif
            // DEBUG ZONE END
            // die if appdata not found
            if (appdataPath == "") { throw new Exception("Could not find AppData folder path."); }
            // init folders
            folders = new()
            {
                { "saves", appdataPath + "Saves\\" },
                { "gamehistory", appdataPath + "History\\" }
            };
            // make folder if not there
            foreach (var folder in folders.Values)
            {
                if (!Directory.Exists(folder)) { Directory.CreateDirectory(folder); }
            }
            // Load theme from settings
            ThemeManager.SetTheme(Properties.Settings.Default.Theme);
            InitializeAudio();
            InitializeComponent();
            // Apply fullscreen setting
            ToggleFullscreen(Properties.Settings.Default.isFullscreen ? FullscreenMode.Fullscreen : FullscreenMode.Windowed);
            Views.Add("Menu", new Views.MainMenu());
            Views.Add("Settings", new Views.Settings());
            Views.Add("History", new Views.GameHistory());
            Views.Add("Solitaire", new Views.Solitaire(empty: true, silent: true));
            Views.Add("Blackjack", new Views.Blackjack(silent: true));
            KeyDown += WindowKeyHandler;
            NavView("Menu");
        }
        public void NavView(string target)
        {
            // handle special targets (like exit)
            if (target.StartsWith("INV_"))
            {
                switch (target)
                {
                    case "INV_EXIT":
                        Application.Current.Shutdown();
                        return;
                    case "INV_CONTINUE":
                        ContinueGame();
                        return;
                }
            }
            if (!Views.ContainsKey(target))
            {
                throw new ArgumentException($"No view found for target {target}");
            }
            // if resettable, reset the view
            if (Views[target] is CardGame.IResettable resettable)
            {
                Views[target] = resettable.Reset();
            }
            ScreenHost.Content = Views[target];
        }

        private void InitializeAudio()
        {
            if (music == null)
            {
                musicReady = false;   // reset ready
                try
                {
                    music = new MediaPlayer();
                    music.Volume = Properties.Settings.Default.VolumeMusic;
                    music.MediaEnded += (s, e) => { music.Position = TimeSpan.Zero; };
                    music.MediaOpened += async (s, e) => { musicReady = true; await Task.Delay(500); music?.Play(); };
                    music.MediaFailed += (s, e) =>
                    {
                        System.Console.Error.WriteLine($"Failed to load audio: {e.ErrorException?.Message}");
                        music = null;
                    };

                    // Use file:// URI with application base directory
                    string audioPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Assets", "Music", "MUS_background.wav");

                    if (!System.IO.File.Exists(audioPath))
                    {
                        System.Console.Error.WriteLine($"Audio file not found at: {audioPath}");
                        music = null;
                        return;
                    }

                    music.Open(new Uri(audioPath, UriKind.Absolute));
                }
                catch (Exception ex)
                {
                    System.Console.Error.WriteLine($"Failed to initialize sound: {ex.Message}");
                    music = null;
                }
            }
        }

        public static string ReadMagicString(BinaryReader reader)
        {
            var sb = new StringBuilder();
            byte b;
            while ((b = reader.ReadByte()) != 0)  // Read until null terminator
            {
                sb.Append((char)b);
            }
            return sb.ToString();
        }

        private void ContinueGame()
        {
            if (File.Exists(folders["saves"] + "autosave.sav"))
            {
                try
                {
                    using (var stream = new FileStream(folders["saves"] + "autosave.sav", FileMode.Open, FileAccess.Read))
                    {
                        var reader = new BinaryReader(stream);
                        var magic = ReadMagicString(reader);

                        switch (magic)
                        {
                            case "SAVE_SOLITAIRE_KLONDIKE":
                                // Bypass NavView to avoid Reset() creating a fresh game
                                var solitaire = new Views.Solitaire(empty: true);
                                Views["Solitaire"] = solitaire;
                                ScreenHost.Content = solitaire;
                                solitaire?.LoadGameAsync(folders["saves"] + "autosave.sav");
                                break;
                            default:
                                MessageBox.Show("Unknown save format.", "Load Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load save: {ex.Message}", "Load Error");
                }
            }
            else
            {
                MessageBox.Show(this, "No saved game found.", "Load Failed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void WindowKeyHandler(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (ScreenHost.Content is IContinuable continuable) // add "&& Settings.config.autosaveOnExit" when settings implemented
                {
                    e.Handled = true;  // Prevent default behavior
                    try
                    {
                        Directory.CreateDirectory(folders["saves"]);  // Ensure folder exists
                        await continuable.SaveGameAsync(folders["saves"] + "autosave.sav");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to save game: {ex.Message}", "Save Error");
                    }
                }
                if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
                {
                    Application.Current.Shutdown();
                }
                ReturnToMenuDialog(sender, e);
            }
            if (e.Key == Key.F11)
            {
                ToggleFullscreen();
                if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
                {
                    // restore original window size on Shift + F11
                    Application.Current.MainWindow.Width = 800;
                    Application.Current.MainWindow.Height = 450;
                }
            }
        }
        private void ReturnToMenuDialog(object sender, KeyEventArgs e)
        {
            if (ScreenHost.Content != Views["Menu"])
            {
                var result = MessageBox.Show(this, "Return to menu?", "Confirm Return", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    NavView("Menu");
                }
            }
        }
        public static void ToggleFullscreen(FullscreenMode mode = 0)    // default: toggle
        {
            if (Application.Current.MainWindow == null) return;
            switch (mode)
            {
                case FullscreenMode.Fullscreen:
                    Application.Current.MainWindow.WindowStyle = WindowStyle.None;
                    Application.Current.MainWindow.WindowState = WindowState.Maximized;
                    break;
                case FullscreenMode.Windowed:
                    Application.Current.MainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
                    Application.Current.MainWindow.WindowState = WindowState.Normal;
                    break;
                case FullscreenMode.Toggle:
                    // toggle between maximized and fullscreen
                    if (Application.Current.MainWindow.WindowState == WindowState.Maximized)
                    { ToggleFullscreen(FullscreenMode.Windowed); }
                    else
                    { ToggleFullscreen(FullscreenMode.Fullscreen); }
                    break;
            }
        }
        public static MainWindow Window()
        {
            return (MainWindow)Application.Current.MainWindow;
        }
    }
}

namespace CardGame
{
    public interface IResettable
    {
        UserControl Reset();
    }
    public interface IContinuable
    {
        Task SaveGameAsync(string filePath);
        Task LoadGameAsync(string filePath);
    }
    public enum FullscreenMode : int
    {
        Toggle = 0,
        Windowed,
        Fullscreen,
    }
}
