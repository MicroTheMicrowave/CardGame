using CardGame.Resources;
using CardGame.Windows;

namespace CardGame.Properties {
    
    
    // This class allows you to handle specific events on the settings class:
    //  The SettingChanging event is raised before a setting's value is changed.
    //  The PropertyChanged event is raised after a setting's value is changed.
    //  The SettingsLoaded event is raised after the setting values are loaded.
    //  The SettingsSaving event is raised before the setting values are saved.
    internal sealed partial class Settings {
        
        public Settings() {
            // this.SettingsSaving += this.SettingsSavingEventHandler;
            SettingChanging += SettingChangingEventHandler;
        }
        
        private void SettingChangingEventHandler(object sender, System.Configuration.SettingChangingEventArgs e) {
            switch(e.SettingName) {
                case "Theme":
                    ThemeManager.SetTheme((string)e.NewValue);
                    break;
                case "isFullscreen":
                    MainWindow.ToggleFullscreen((bool)e.NewValue ? FullscreenMode.FULLSCREEN : FullscreenMode.WINDOWED);
                    break;
                case "VolumeSFX":
                    // man sfx doesn't even exist yet
                    break;
                case "VolumeMusic":
                    // do music when music done
                    break;
                default:
                    return;
            }
            this.Save(); // save on change
        }
        /*
        private void SettingsSavingEventHandler(object sender, System.ComponentModel.CancelEventArgs e) {
            // Add code to handle the SettingsSaving event here.
        }
        */
    }
}
