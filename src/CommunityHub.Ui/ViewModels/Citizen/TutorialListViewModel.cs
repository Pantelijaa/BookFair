using CommunityHub.Ui.ViewModels.Base;

namespace CommunityHub.Ui.ViewModels.Citizen
{
    /// <summary>
    /// ViewModel za stranicu sa listom video tutorijala.
    /// Navigacione akcije se podižu kao događaji — code-behind ih prosleđuje
    /// NavigationService-u jer WPF NavigationService nije dostupan van View sloja.
    /// </summary>
    public class TutorialListViewModel : ViewModelBase
    {
        public event Action<int>? PlayRequested;
        public event Action? BackToHelpRequested;

        public System.Windows.Input.ICommand PlayCommand { get; }
        public System.Windows.Input.ICommand BackToHelpCommand { get; }

        public TutorialListViewModel()
        {
            PlayCommand = new RelayCommand(param =>
            {
                if (param is string s && int.TryParse(s, out int id))
                    PlayRequested?.Invoke(id);
            });

            BackToHelpCommand = new RelayCommand(_ => BackToHelpRequested?.Invoke());
        }
    }
}
