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

namespace CardGame.Resources
{
    /// <summary>
    /// Interaction logic for NavigationButton.xaml
    /// </summary>
    public partial class NavigationButton : Button
    {
        public NavigationButton()
        {
            InitializeComponent();
            if (!DisableNavigation) { Click += Navigate; }
            
            // animation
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

            Storyboard.SetTarget(menuNavigationLeftAnim, this);
            Storyboard.SetTargetProperty(menuNavigationLeftAnim, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
            menuNavigationLeft.Children.Add(menuNavigationLeftAnim);

            Storyboard.SetTarget(menuNavigationRightAnim, this);
            Storyboard.SetTargetProperty(menuNavigationRightAnim, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.X)"));
            menuNavigationRight.Children.Add(menuNavigationRightAnim);

            this.RenderTransform = new TranslateTransform(0, 0);
            animation = new Tuple<Storyboard, Storyboard>(menuNavigationLeft, menuNavigationRight);

            this.MouseEnter += HoverEnter;
            this.MouseLeave += HoverExit;
        }
        private void Navigate(object sender, EventArgs e)
        {
            if (sender is CardGame.Resources.NavigationButton navButton && navButton.Target != null && !DisableNavigation)
            {
                (Application.Current.MainWindow as MainWindow)?.NavView(navButton.Target);
            }
        }
        private void HoverEnter(object sender, EventArgs e)
        {
            if (sender is not Button button) return;
            button.Background = new SolidColorBrush(Color.FromArgb(255, 255, 128, 128));
            animation.Item1.Stop();
            animation.Item2.Begin();
        }
        private void HoverExit(object sender, EventArgs e)
        {
            if (sender is not Button button) return;
            button.Background = new LinearGradientBrush(Color.FromArgb(255, 119, 45, 45), Color.FromArgb(255, 255, 0, 0), 0.0);
            animation.Item1.Begin();
            animation.Item2.Stop();
        }
        public static readonly DependencyProperty TargetProperty =
            DependencyProperty.Register(
                nameof(Target),
                typeof(string),
                typeof(NavigationButton),
                new PropertyMetadata(string.Empty)
            );
        public static readonly DependencyProperty DisableNavigationProperty =
            DependencyProperty.Register(
                nameof(DisableNavigation),
                typeof(bool),
                typeof(NavigationButton),
                new PropertyMetadata(false)
            );

        public string Target
        {
            get => (string)GetValue(TargetProperty);
            set => SetValue(TargetProperty, value);
        }
        public bool DisableNavigation
        {
            get => (bool)GetValue(DisableNavigationProperty);
            set => SetValue(DisableNavigationProperty, value);
        }
        private Tuple<Storyboard, Storyboard> animation;

    }
}
