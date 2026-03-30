using System;
using System.Collections.Generic;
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

namespace CardGame.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        readonly Dictionary<string, UserControl> Views = new Dictionary<string, UserControl>();
        public MainWindow()
        {
            ThemeManager.SetTheme("Default");   // change to last used theme when settings implemented
            InitializeComponent();
            Views.Add("Menu", new Views.MainMenu());
            Views.Add("Settings", new Views.Settings());
            Views.Add("Solitaire", new Views.Solitaire());
            Views.Add("Blackjack", new Views.Blackjack());
            KeyDown += WindowKeyHandler;
            ScreenHost.Content = Views["Menu"];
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
                        break;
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
        private void WindowKeyHandler(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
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
                var result = MessageBox.Show(this, "Return to menu? Unsaved progress will be lost.", "Confirm Return", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    NavView("Menu");
                }
            }
        }
        public void ToggleFullscreen()
        {
            if (Application.Current.MainWindow == null) return;
            // toggle between maximized and fullscreen
            if (Application.Current.MainWindow.WindowState == WindowState.Maximized)
            {
                Application.Current.MainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
                Application.Current.MainWindow.WindowState = WindowState.Normal;
            }
            else
            {
                Application.Current.MainWindow.WindowStyle = WindowStyle.None;
                Application.Current.MainWindow.WindowState = WindowState.Maximized;
            }
        }
    }
}

namespace CardGame
{
    public interface IResettable
    {
        UserControl Reset();
    }
}
