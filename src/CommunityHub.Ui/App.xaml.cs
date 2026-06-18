using CommunityHub.Application.API;
using CommunityHub.Ui.Services;
using CommunityHub.Ui.Services.Interfaces;
using CommunityHub.Ui.ViewModels.Resident;
using CommunityHub.Ui.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Windows;

namespace CommunityHub.Ui
{
    public partial class App : System.Windows.Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            RegisterModules(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void RegisterModules(ServiceCollection services)
        {
            services.AddLogging();

            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IWindowService, WindowService>();
            services.AddSingleton<ICurrentUserSession, CurrentUserSession>();
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<ITranslationService, TranslationService>();
            services.AddSingleton<ISwipeGestureService, SwipeGestureService>();
            services.AddSingleton<ITooltipHelpService, TooltipHelpService>();

            services.AddTransient<LogInForm>();

            RegisterManagerModules(services);
            RegisterResidentModules(services);
            RegisterCoordinatorModules(services);
            RegisterCitizenModules(services);
            RegisterServicerModules(services);

            services.ConfigureApplicationModule();
        }

        private void RegisterManagerModules(ServiceCollection services)
        {
            services.AddTransient<Views.Manager.HomeWindow>();
            services.AddTransient<Views.Manager.Pages.HomePage>();
            services.AddTransient<Views.Manager.Pages.AddBuildingPage>();
            services.AddTransient<Views.Manager.Pages.ManageAccessRequestsPage>();
            services.AddTransient<Views.Manager.Pages.InspectBuildingsPage>();
            services.AddTransient<Views.Manager.Pages.SettingsPage>();
            services.AddTransient<Views.Manager.Pages.AddSharedRoomPage>();
            services.AddTransient<Views.Manager.Pages.AdvertisementsPage>();
            services.AddTransient<Views.Manager.Pages.AssemblyPage>();
            services.AddTransient<Views.Manager.Pages.ScheduleAssemblyPage>();
            services.AddTransient<Views.Manager.Pages.ProblemPage>();

            services.AddTransient<ViewModels.Manager.HomePageViewModel>();
            services.AddTransient<ViewModels.Manager.AddBuildingViewModel>();
            services.AddTransient<ViewModels.Manager.ManageAccessRequestsViewModel>();
            services.AddTransient<ViewModels.Manager.InspectBuildingsViewModel>();
            services.AddTransient<ViewModels.Manager.SettingsPageViewModel>();
            services.AddTransient<ViewModels.Manager.AddSharedRoomViewModel>();
            services.AddTransient<ViewModels.Manager.AdvertisementsViewModel>();
            services.AddTransient<ViewModels.Manager.AssemblyViewModel>();
            services.AddTransient<ViewModels.Manager.ScheduleAssemblyViewModel>();
            services.AddTransient<ViewModels.Manager.ProblemViewModel>();
        }

        private void RegisterResidentModules(ServiceCollection services)
        {
            services.AddTransient<Views.Resident.ProfileWindow>();
            services.AddTransient<Views.Resident.HomeWindow>();
            services.AddTransient<Views.Resident.Pages.BuildingSearchPage>();
            services.AddTransient<Views.Resident.Pages.MyRequestsPage>();
            services.AddTransient<Views.Resident.Pages.SharedRoomsPage>();
            services.AddTransient<Views.Resident.Pages.AdvertisementBoardPage>();
            services.AddTransient<Views.Resident.Pages.MySharedRoomRequestsPage>();
            services.AddTransient<Views.Resident.Pages.NotificationsPage>();
            services.AddTransient<Views.Resident.Pages.ResidentProblemsPage>();
            services.AddTransient<Views.Resident.Pages.AssembliesPage>();
            services.AddTransient<Views.Resident.Windows.BookHelpWindow>();
            services.AddTransient<Views.Resident.Windows.MyAdBookingsWindow>();
            services.AddTransient<Views.Resident.Windows.CreateAdvertisementWindow>();
            services.AddTransient<Views.Resident.Windows.SubmitRequestWindow>();



            services.AddTransient<ViewModels.Resident.AdvertisementBoardViewModel>();
            services.AddTransient<ViewModels.Resident.AdvertisementItemViewModel>();
            services.AddTransient<ViewModels.Resident.CreateAdvertisementViewModel>();
            services.AddTransient<ViewModels.Resident.BookHelpViewModel>();
            services.AddTransient<ViewModels.Resident.MyAdBookingsViewModel>();
            services.AddTransient<ViewModels.Resident.SharedRoomsViewModel>();
            services.AddTransient<ViewModels.Resident.MySharedRoomRequestsViewModel>();
            services.AddTransient<ViewModels.Resident.NotificationsViewModel>();
            services.AddTransient<ViewModels.Resident.ResidentProblemsViewModel>();
            services.AddTransient<ViewModels.Resident.AssembliesViewModel>();
        }

        private void RegisterCoordinatorModules(ServiceCollection services)
        {
            services.AddTransient<Views.Coordinator.HomeWindow>();
            services.AddTransient<Views.Coordinator.Pages.AddDistrictPage>();
            services.AddTransient<Views.Coordinator.Pages.RequestManagmentPage>();
            services.AddTransient<Views.Coordinator.Pages.RejectionReasonDialog>();
            services.AddTransient<Views.Coordinator.Pages.StatisticPage>();
            services.AddTransient<Views.Coordinator.Pages.ScheduleDialog>();
            services.AddTransient<Views.Coordinator.Pages.RequestManagmentPage>();
            services.AddTransient<Views.Coordinator.Pages.VotingTiebreakerDialog>();
            services.AddTransient<Views.Coordinator.Pages.VotingDialog>();
            services.AddTransient<Views.Coordinator.Pages.ServicePage>();


            services.AddTransient<ViewModels.Coordinator.AddDistrictViewModel>();
            services.AddTransient<ViewModels.Coordinator.RequestManagmentViewModel>();
            services.AddTransient<ViewModels.Coordinator.StatisticViewModel>();
            services.AddTransient<ViewModels.Coordinator.ScheduleDialogViewModel>();
            services.AddTransient<ViewModels.Coordinator.VotingDialogViewModel>();
            services.AddTransient<ViewModels.Coordinator.VotingTiebreakerDialogViewModel>();
        }

        private void RegisterCitizenModules(ServiceCollection services)
        {
            services.AddTransient<Views.Citizen.HomeWindow>();
            services.AddTransient<Views.Citizen.ProfileWindow>();
            services.AddTransient<Views.Citizen.Pages.DistrictSearchPage>();
            services.AddTransient<Views.Citizen.Pages.MyRequestsPage>();
            services.AddTransient<Views.Citizen.Pages.EventsPage>();
            services.AddTransient<Views.Citizen.Pages.MeetingsPage>();
            services.AddTransient<Views.Citizen.Pages.TrustRecordPage>();

            services.AddTransient<ViewModels.Citizen.EventsViewModel>();
            services.AddTransient<ViewModels.Citizen.MeetingViewModel>();
            services.AddTransient<ViewModels.Citizen.TrustRecordViewModel>();
            services.AddTransient<ViewModels.Citizen.DistrictSearchViewModel>();
            services.AddTransient<ViewModels.Citizen.MyRequestsViewModel>();
        }

        private void RegisterServicerModules(ServiceCollection services)
        {
            services.AddTransient<Views.Servicer.ProfileWindow>();
            services.AddTransient<Views.Servicer.ServiceRegistrationWindow>();
            services.AddTransient<Views.Servicer.ForumListWindow>();
            services.AddTransient<Views.Servicer.ForumDetailsWindow>();
            services.AddTransient<Views.Servicer.CreateForumWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Osigurava da format datuma/vremena bude nezavisan od sistemskih podešavanja
            var culture = new System.Globalization.CultureInfo("sr-Latn-RS");
            culture.DateTimeFormat.ShortDatePattern = "dd.MM.yyyy";
            culture.DateTimeFormat.LongDatePattern = "dd. MMMM yyyy";
            culture.DateTimeFormat.ShortTimePattern = "HH:mm";
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;

            // WPF StringFormat u XAML-u koristi FrameworkElement.Language — mora se eksplicitno postaviti
            System.Windows.FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(System.Windows.FrameworkElement),
                new System.Windows.FrameworkPropertyMetadata(
                    System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag)));

            MainWindow = ServiceProvider.GetRequiredService<LogInForm>();
            MainWindow.Show();
        }
    }
}