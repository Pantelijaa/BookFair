using CommunityHub.Ui.Localization;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Globalization;

namespace CommunityHub.Ui.Services
{
    public class TranslationService : ITranslationService
    {
        private static ITranslationService _instance;
        public static ITranslationService Instance => _instance ??= App.ServiceProvider.GetRequiredService<ITranslationService>();
        public event PropertyChangedEventHandler PropertyChanged;

        public CultureInfo CurrentLanguage { get; private set; }

        public string this[string key]
        {
            get
            {
                string? translatedValue = Strings.ResourceManager.GetString(key, CurrentLanguage);
                return translatedValue ?? $"[{key}]";
            }
        }

        public TranslationService()
        {
            ChangeLanguage("sr-RS");
        }

        public void ChangeLanguage(string cultureCode)
        {
            CurrentLanguage = new CultureInfo(cultureCode);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }
}
