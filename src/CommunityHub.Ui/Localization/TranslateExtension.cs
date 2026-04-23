
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Data;
using System.Windows.Markup;

namespace CommunityHub.Ui.Localization
{
    [MarkupExtensionReturnType(typeof(string))]
    public class TranslateExtension : MarkupExtension
    {
        [ConstructorArgument("key")]
        public string Key { get; set; }

        public TranslateExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (string.IsNullOrEmpty(Key))
            {
                return string.Empty;
            }

            if (App.ServiceProvider == null)
            {
                return $"[{Key}]";
            }

            ITranslationService? translationService = App.ServiceProvider.GetService<ITranslationService>();

            if (translationService == null)
            {
                return $"[{Key}]";
            }

            Binding binding = new Binding($"[{Key}]")
            {
                Source = translationService,
                Mode = BindingMode.OneWay
            };

            return binding.ProvideValue(serviceProvider);
        }
    }
}
