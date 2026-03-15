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
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class Settings : UserControl
    {
        public Settings()
        {
            InitializeComponent();
        }
        public void buttonReturnClick(object sender, RoutedEventArgs e)
        {
            // save settings
            // go to main menu (+ play anim)
        }
        
        /* Settings:
         * - audio
         *   - master
         *   - sfx
         *   - music
         * - visual
         *   - resolution
         *   - fullscreen
         * - gameplay
         *   - hold/release or click to pick-up/drop
         *   - show timer
         */
    }
}
