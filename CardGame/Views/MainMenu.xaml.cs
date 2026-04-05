using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CardGame.Views
{
    /// <summary>
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : UserControl, CardGame.IResettable
    {
        public MainMenu()
        {
            InitializeComponent();
            //InitializeAnimations();   // uncomment when works
            ContinueButton.Visibility = File.Exists(((MainWindow)Application.Current.MainWindow).folders["saves"] + "autosave.sav") ? Visibility.Visible : Visibility.Collapsed;
        }
        private void InitializeAnimations()
        {
            // insert the background animation here when it's fixed
        }
        private void GameSelectExpand(object sender, RoutedEventArgs e)
        {
            if (GameSubmenu.Visibility == Visibility.Collapsed)
            {
                // Expand: show and animate height
                GameSubmenu.Visibility = Visibility.Visible;
                GameSubmenu.UpdateLayout();
                
                var expandAnim = new DoubleAnimation
                {
                    From = 0,
                    To = GameSubmenu.ActualHeight,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var storyboard = new Storyboard();
                Storyboard.SetTarget(expandAnim, GameSubmenu);
                Storyboard.SetTargetProperty(expandAnim, new PropertyPath(FrameworkElement.HeightProperty));
                storyboard.Children.Add(expandAnim);
                storyboard.Begin();
            }
            else
            {
                // Collapse: animate height to 0
                var collapseAnim = new DoubleAnimation
                {
                    From = GameSubmenu.ActualHeight,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var storyboard = new Storyboard();
                Storyboard.SetTarget(collapseAnim, GameSubmenu);
                Storyboard.SetTargetProperty(collapseAnim, new PropertyPath(FrameworkElement.HeightProperty));
                storyboard.Children.Add(collapseAnim);
                storyboard.Completed += (s, e) => GameSubmenu.Visibility = Visibility.Collapsed;
                storyboard.Begin();
            }
        }
        private void GameSelectCollapse(object sender, RoutedEventArgs e)
        {
            if (GameSubmenu.Visibility == Visibility.Visible)
            {
                // Only collapse if visible, ignore if already collapsed
                var collapseAnim = new DoubleAnimation
                {
                    From = GameSubmenu.ActualHeight,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.3),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var storyboard = new Storyboard();
                Storyboard.SetTarget(collapseAnim, GameSubmenu);
                Storyboard.SetTargetProperty(collapseAnim, new PropertyPath(FrameworkElement.HeightProperty));
                storyboard.Children.Add(collapseAnim);
                storyboard.Completed += (s, e) => GameSubmenu.Visibility = Visibility.Collapsed;
                storyboard.Begin();
            }
        }
        public UserControl Reset()
        {
            return new MainMenu();  // Returns fresh instance with updated visibility
        }
    }
}
