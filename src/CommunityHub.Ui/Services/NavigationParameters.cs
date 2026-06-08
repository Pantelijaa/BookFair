namespace CommunityHub.Ui.Services;

/// <summary>
/// Singleton servis koji čuva parametre između Frame navigacija.
///
/// zasto?
///   WPF DI ne može da ubaci runtime parametre (npr. buildingId koji se
///   zna tek kada korisnik klikne dugme) u konstruktore koje DI kontejner
///   kreira. Umesto toga, pre navigacije na sledeću stranicu, caller
///   upiše parametre ovde, a ViewModel na ciljanoj strani ih pročita
///   u svom konstruktoru.
///
/// primer:
///   Kad korisnik klikne "Zakaži pomoć" na oglasu sa Id=42:
///   navParams.AdvertisementId = 42;
///   NavigationService.Navigate(App.ServiceProvider.GetRequiredService<BookHelpPage>());
///
///   BookHelpViewModel konstruktor:
///   _myAdId = navParams.AdvertisementId; // čita 42
/// </summary>
public class NavigationParameters
{
    public long BuildingId { get; set; }
    public long AdvertisementId { get; set; }
    public string AdvertisementDescription { get; set; } = string.Empty;
}