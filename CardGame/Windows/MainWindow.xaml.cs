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
            InitializeComponent();
            Views.Add("Menu", new Views.MainMenu());
            Views.Add("Settings", new Views.Settings());
            Views.Add("Solitaire", new Views.Solitaire());
            //Views.Add("Blackjack", new Views.Blackjack());  // uncomment when blackjack window ~~is impmemented~~ exists
            ScreenHost.Content = Views["Menu"];
        }
        public void NavView(string target)
        {
            ScreenHost.Content = Views[target];
        }
    }
}
