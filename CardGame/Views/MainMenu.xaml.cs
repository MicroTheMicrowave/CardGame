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
        private Dictionary<Button, (Storyboard left, Storyboard right)> _buttonAnimations = new();

        private void InitializeAnimations()
        {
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

            Storyboard.SetTarget(backgroundScrollX, BackgroundOffset);
            Storyboard.SetTargetProperty(backgroundScrollX, new PropertyPath(TranslateTransform.XProperty));
            _backgroundScroll.Children.Add(backgroundScrollX);
            
            Storyboard.SetTarget(backgroundScrollY, BackgroundOffset);
            Storyboard.SetTargetProperty(backgroundScrollY, new PropertyPath(TranslateTransform.YProperty));
            _backgroundScroll.Children.Add(backgroundScrollY);

            // lambda to create hover animations for buttons
            Action<UIElement> lambdaHoverAnimation = (child) =>
            {
                if (child is not Button button) return;

                var menuNavigationLeftAnim = new DoubleAnimation
                {
                    From = 20,
                    To = 0,
                    Duration = TimeSpan.FromSeconds(0.2),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                    AutoReverse = false
                };
                var menuNavigationRightAnim = new DoubleAnimation
                {
                    From = 0,
                    To = 20,
                    Duration = TimeSpan.FromSeconds(0.2),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                    AutoReverse = false
                };

                Storyboard menuNavigationLeft = new Storyboard();
                Storyboard menuNavigationRight = new Storyboard();

                menuNavigationLeftAnim.AutoReverse = false;
                menuNavigationRightAnim.AutoReverse = false;

                Storyboard.SetTarget(menuNavigationLeftAnim, button);
                Storyboard.SetTargetProperty(menuNavigationLeftAnim, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
                menuNavigationLeft.Children.Add(menuNavigationLeftAnim);

                Storyboard.SetTarget(menuNavigationRightAnim, button);
                Storyboard.SetTargetProperty(menuNavigationRightAnim, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
                menuNavigationRight.Children.Add(menuNavigationRightAnim);

                child.RenderTransform = new TranslateTransform(0, 0);
                _buttonAnimations[button] = (menuNavigationLeft, menuNavigationRight);

                child.MouseEnter += MenuButtonEnterHover;
                child.MouseLeave += MenuButtonExitHover;
            };
            
            // apply to all main menu buttons
            foreach (UIElement child in panelNavigation.Children)
            {
                lambdaHoverAnimation(child);
            }
            // submenu too
            foreach (UIElement child in GameSubmenu.Children)
            {
                lambdaHoverAnimation(child);
            }
            // possible future buttons here as well

            // start background animation
            _backgroundScroll.Begin();
        }
        private void GameSelectExpand(object sender, EventArgs e)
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
        private void GameSelectCollapse(object sender, EventArgs e)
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
        private void Navigate_Solitaire(object sender, EventArgs e)
        {
            (Application.Current.MainWindow as MainWindow)?.NavView("Solitaire");
        }
        private void Navigate_Blackjack(object sender, EventArgs e)
        {
            (Application.Current.MainWindow as MainWindow)?.NavView("Blackjack");
        }
        private void Navigate_Settings(object sender, EventArgs e)
        {
            (Application.Current.MainWindow as MainWindow)?.NavView("Settings");
        }
        private void Navigate_Exit(object sender, EventArgs e)
        {
            Application.Current.MainWindow.Close();
        }
        private void MenuButtonEnterHover(object sender, EventArgs e)
        {
            if (sender is not Button button) return;
            button.Background = new SolidColorBrush(Color.FromArgb(255, 255, 128, 128));
            
            if (_buttonAnimations.TryGetValue(button, out var anims))
            {
                anims.left.Stop();
                anims.right.Begin();
            }
        }
        private void MenuButtonExitHover(object sender, EventArgs e)
        {
            if (sender is not Button button) return;
            button.Background = new LinearGradientBrush(Color.FromArgb(255, 119, 45, 45), Color.FromArgb(255, 255, 0, 0), 0.0);
            
            if (_buttonAnimations.TryGetValue(button, out var anims))
            {
                anims.right.Stop();
                anims.left.Begin();
            }
        }
        internal class LinearEase : IEasingFunction
        {
            public double Ease (double time) { return time; }
        }
        Storyboard _backgroundScroll;
    }
}
