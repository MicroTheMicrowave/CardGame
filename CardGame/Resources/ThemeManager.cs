using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;

namespace CardGame.Resources
{
    public static class ThemeManager
    {
        private readonly static List<string> themes = new List<string>()
        {
            "Default",
            "Rustic"
        };
        public static void SetTheme(string themeName)
        {
            var app = Application.Current;
            var dictionaries = app.Resources.MergedDictionaries;

            // get the new theme uri
            Uri newSource;
            try
            {
                newSource = new Uri($"/Assets/{themeName}/{themeName}.xaml", UriKind.Relative);
            }
            // if uri invalid, fail gracefully (keep current theme)
            catch (Exception)
            {
                throw;  // catch one when you have the time and figure out how to handle them.
            }

            // find the new theme
            var newTheme = new ResourceDictionary { Source = newSource };

            // Find and remove the current theme dictionary
            var currentTheme = dictionaries
                .FirstOrDefault(d => d.Source?.OriginalString.Contains("/Assets/") == true);
            if (currentTheme != null)
            { dictionaries.Remove(currentTheme); }

            // add the new theme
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
            return themes;
        }
    }
}
