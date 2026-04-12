using CardGame.Resources;
using CardGame.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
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
    public partial class Settings : UserControl, INotifyPropertyChanged
    {
        private List<string>? _availableThemes;
        
        public List<string>? AvailableThemes
        {
            get { return _availableThemes; }
            set { SetProperty(ref _availableThemes, value); }
        }

        public string SelectedTheme
        {
            get { return Properties.Settings.Default.Theme; }
            set { SetSetting(SettingType.Theme, value); }
        }

        public bool IsFullscreen
        {
            get { return Properties.Settings.Default.isFullscreen; }
            set { SetSetting(SettingType.Fullscreen, value); }
        }

        public double VolumeSFX
        {
            get { return Properties.Settings.Default.VolumeSFX; }
            set { SetSetting(SettingType.VolumeSFX, value); }
        }

        public double VolumeMusic
        {
            get { return Properties.Settings.Default.VolumeMusic; }
            set { SetSetting(SettingType.VolumeMusic, value); }
        }

        public Settings()
        {
            AvailableThemes = ThemeManager.GetThemes();
            InitializeComponent();
            DataContext = this;
        }

        public void SetSetting(SettingType setting, object value)
        {
            switch (setting)
            {
                case SettingType.Theme:
                    Properties.Settings.Default.Theme = (string)value;
                    ThemeManager.SetTheme((string)value);
                    break;
                case SettingType.VolumeSFX:
                    Properties.Settings.Default.VolumeSFX = (double)value;
                    break;
                case SettingType.VolumeMusic:
                    Properties.Settings.Default.VolumeMusic = (double)value;
                    break;
                case SettingType.Fullscreen:
                    Properties.Settings.Default.isFullscreen = (bool)value;
                    MainWindow.ToggleFullscreen((bool)value?FullscreenMode.Fullscreen:FullscreenMode.Windowed);
                    break;
                default:
                    throw new ArgumentException("Invalid setting type");
            }
            Properties.Settings.Default.Save();
        }

        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                OnPropertyChanged(propertyName);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void MusicVolumeChanged(object sender, EventArgs e)
        {
            MainWindow.Window().music?.Volume = Properties.Settings.Default.VolumeMusic;
        }

        public enum SettingType
        {
            Theme,
            VolumeSFX,
            VolumeMusic,
            Fullscreen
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
