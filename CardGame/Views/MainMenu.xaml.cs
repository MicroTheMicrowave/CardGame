using CardGame.Windows;
using CardGame.Resources;
using System;
using System.Collections.Generic;
using System.Text;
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
    public partial class MainMenu : UserControl
    {
        public MainMenu()
        {
            InitializeComponent();
            InitializeAnimations();
        }

        private void InitializeAnimations()
        {
            TransformGroup transformGroup = (TransformGroup)FindResource("BackgroundTransform");
            if (transformGroup == null) { return; }
            
            _backgroundTranslateTransform = transformGroup.Children.OfType<TranslateTransform>().FirstOrDefault();
            if (_backgroundTranslateTransform == null) { return; }
            
            // Create a new, unfrozen TranslateTransform for animation
            _backgroundTranslateTransform = new TranslateTransform(_backgroundTranslateTransform.X, _backgroundTranslateTransform.Y);
            
            // Replace the frozen transform in the resource with the new animatable one
            ((TransformGroup)FindResource("BackgroundTransform")).Children[1] = _backgroundTranslateTransform;
            
            _backgroundScroll = new Storyboard() { RepeatBehavior = RepeatBehavior.Forever };
            
            var backgroundScrollX = new DoubleAnimation
            {
                From = 0,
                To = 128,
                Duration = TimeSpan.FromSeconds(10),
                EasingFunction = new LinearEase(),
                AutoReverse = false
            };
            var backgroundScrollY = new DoubleAnimation
            {
                From = 0,
                To = 64,
                Duration = TimeSpan.FromSeconds(10),
                EasingFunction = new LinearEase(),
                AutoReverse = false
            };

            Storyboard.SetTarget(backgroundScrollX, _backgroundTranslateTransform);
            Storyboard.SetTargetProperty(backgroundScrollX, new PropertyPath(TranslateTransform.XProperty));
            _backgroundScroll.Children.Add(backgroundScrollX);

            Storyboard.SetTarget(backgroundScrollY, _backgroundTranslateTransform);
            Storyboard.SetTargetProperty(backgroundScrollY, new PropertyPath(TranslateTransform.YProperty));
            _backgroundScroll.Children.Add(backgroundScrollY);

            _backgroundScroll.Begin();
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
        internal class LinearEase : IEasingFunction
        {
            public double Ease(double time) { return time; }
        }
        private TranslateTransform? _backgroundTranslateTransform;
        private Storyboard _backgroundScroll;
    }
}
