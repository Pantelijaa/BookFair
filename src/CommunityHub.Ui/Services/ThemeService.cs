using CommunityHub.Ui.Services.Interfaces;
using System.Windows;

namespace CommunityHub.Ui.Services
{
    public class ThemeService : IThemeService
    {
        public void SetTheme(string themeName)
        {
            string resourcePath = $"Themes/{themeName}Theme.xaml";
            ResourceDictionary newTheme = new ResourceDictionary 
            { 
                Source = new Uri(resourcePath, UriKind.Relative) 
            };

            var appDictionaries = App.Current.Resources.MergedDictionaries;
            ResourceDictionary oldTheme = appDictionaries.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme.xaml"));
            if (oldTheme != null)
            {
                appDictionaries.Remove(oldTheme);
            }
            appDictionaries.Add(newTheme);
        }
    }
}
