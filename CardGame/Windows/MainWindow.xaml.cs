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

namespace CardGame
{
    public interface IResettable
    {
        UserControl Reset();
    }
}
