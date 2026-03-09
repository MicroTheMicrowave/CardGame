using CardGame.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for Solitaire.xaml
    /// </summary>
    public partial class Solitaire : UserControl
    {
        public Solitaire()
        {
            InitializeComponent();
        }

        private void buttonRedClick(object sender, RoutedEventArgs e)
        {
            var MainWindow = Application.Current.MainWindow as MainWindow;
            MainWindow?.NavView("Menu");
        }
    }
}
