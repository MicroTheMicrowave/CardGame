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
            set { SetSetting(SettingType.THEME, value); }
        }

        public bool IsFullscreen
        {
            get { return Properties.Settings.Default.IsFullscreen; }
            set { SetSetting(SettingType.FULLSCREEN, value); }
        }

        public double VolumeSFX
        {
            get { return Properties.Settings.Default.VolumeSFX; }
            set { SetSetting(SettingType.VOLUME_SFX, value); }
        }

        public double VolumeMusic
        {
            get { return Properties.Settings.Default.VolumeMusic; }
            set { SetSetting(SettingType.VOLUME_MUSIC, value); }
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
                case SettingType.THEME:
                    Properties.Settings.Default.Theme = (string)value;
                    ThemeManager.SetTheme((string)value);
                    break;
                case SettingType.VOLUME_SFX:
                    Properties.Settings.Default.VolumeSFX = (double)value;
                    break;
                case SettingType.VOLUME_MUSIC:
                    Properties.Settings.Default.VolumeMusic = (double)value;
                    break;
                case SettingType.FULLSCREEN:
                    Properties.Settings.Default.IsFullscreen = (bool)value;
                    MainWindow.ToggleFullscreen((bool)value?FullscreenMode.FULLSCREEN:FullscreenMode.WINDOWED);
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
            MainWindow.Window().Music?.Volume = Properties.Settings.Default.VolumeMusic;
        }

        public enum SettingType
        {
            THEME,
            VOLUME_SFX,
            VOLUME_MUSIC,
            FULLSCREEN
        }
    }
}
