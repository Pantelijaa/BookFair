using CommunityHub.Ui.Localization;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Globalization;

namespace CommunityHub.Ui.Services
{
    public class TranslationService : ITranslationService
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public CultureInfo CurrentLanguage { get; private set; }

        private readonly string[] _supportedLanguages = { "sr-RS", "en-US" };
        private const string DefaultFallbackLanguage = "en-US";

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
            SetInitialLanguage();
        }

        private void SetInitialLanguage()
        {
            string systemCultureName = CultureInfo.CurrentUICulture.Name;

            string? targetLanguage = _supportedLanguages.FirstOrDefault(lang =>
                lang.Equals(systemCultureName, StringComparison.OrdinalIgnoreCase) ||
                lang.StartsWith(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(targetLanguage))
            {
                targetLanguage = DefaultFallbackLanguage;
            }

            ChangeLanguage(targetLanguage);
        }
        public void ChangeLanguage(string cultureCode)
        {
            CurrentLanguage = new CultureInfo(cultureCode);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }
}
