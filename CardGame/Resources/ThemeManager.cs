using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;

namespace CardGame.Resources
{
    public static class ThemeManager
    {
        private readonly static List<string> THEMES = new List<string>()
        {
            "Default"
        };
        public static void SetTheme(string themeName)
        {
            var app = Application.Current;
            var dictionaries = app.Resources.MergedDictionaries;

            // Find and remove the current theme dictionary
            var currentTheme = dictionaries
                .FirstOrDefault(d => d.Source?.OriginalString.Contains("/Assets/") == true);

            if (currentTheme != null)
                dictionaries.Remove(currentTheme);

            // Add the new theme dictionary
            var newTheme = new ResourceDictionary
            {
                Source = new Uri($"/Assets/{themeName}/{themeName}.xaml", UriKind.Relative)
            };

            dictionaries.Add(newTheme);
        }

        public static string GetCurrentTheme()
        {
            var current = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source?.OriginalString.Contains("/Assets/") == true);

            return current?.Source?.OriginalString.Split('/')[2] ?? "Default";
        }

        public static List<string> GetThemes()
        {
            return THEMES;
        }
    }
}
