using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class MyRequestsPage : Page
    {
        // 1. Definiši default konstruktor (za XAML parser)
        public MyRequestsPage()
        {
            InitializeComponent();
        }

        // 2. Definiši konstruktor sa parametrima (za Dependency Injection)
        public MyRequestsPage(
            IDistrictAccessRequestService requestService,
            ICitizenService citizenService,
            long userId) : this() // Poziva default konstruktor prvo
        {
            this.DataContext = new MyRequestsViewModel(requestService, citizenService, userId);
        }
    }
}