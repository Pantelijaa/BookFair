using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface ITranslationService : INotifyPropertyChanged
    {
        string this[string key] { get; }
        CultureInfo CurrentLanguage { get; }
        void ChangeLanguage(string cultureCode);
    }
}
