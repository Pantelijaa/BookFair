using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class DistrictSearchPage : Page
    {
        private readonly DistrictSearchViewModel _vm;
        private readonly ITooltipHelpService _tooltipHelpService;

        private System.Collections.Generic.List<string> _imagePaths = new();
        private int _currentImageIndex = 0;

        public DistrictSearchPage(
            IDistrictService districtService,
            ICitizenService citizenService,
            IDistrictAccessRequestService requestService,
            ICountryService countryService,
            long userId)
        {
            InitializeComponent();

            _vm = new DistrictSearchViewModel(
                districtService, citizenService, requestService, countryService, userId);

            _vm.DistrictSelected += OnDistrictSelected;
            _vm.NavigateToMyRequests += OnNavigateToMyRequests;

            cmbCity.ItemsSource = _vm.Cities;

            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
            Unloaded += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;

            UpdateTooltipIcons();
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipIcons();

        private void UpdateTooltipIcons()
        {
            var vis = _tooltipHelpService.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            if (iconSearchHelp != null) iconSearchHelp.Visibility = vis;
            if (iconJoinHelp != null) iconJoinHelp.Visibility = vis;
        }

        // ── Search ──────────────────────────────────────────────────────────

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtStreet.Text))
                {
                    var parts = txtStreet.Text.Trim().Split(' ');
                    if (parts.Length > 1 && int.TryParse(parts[^1], out _))
                    {
                        _vm.Street = string.Join(" ", parts[..^1]);
                        _vm.StreetNumber = parts[^1];
                    }
                    else
                    {
                        _vm.Street = txtStreet.Text.Trim();
                        _vm.StreetNumber = string.Empty;
                    }
                }
                else
                {
                    _vm.Street = string.Empty;
                    _vm.StreetNumber = string.Empty;
                }

                _vm.Name = txtName.Text;
                _vm.SelectedCity = cmbCity.SelectedItem as CityDto;

                _vm.Search();

                lstDistricts.ItemsSource = _vm.Results;
                txtResultCount.Text = _vm.Results?.Count > 0
                    ? $"{_vm.Results.Count} rezultat(a)"
                    : "Nema rezultata";

                pnlDetails.Visibility = Visibility.Collapsed;
                pnlPlaceholder.Visibility = Visibility.Visible;

                if (!string.IsNullOrWhiteSpace(_vm.ErrorMessage))
                    MessageBox.Show(_vm.ErrorMessage, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (!string.IsNullOrWhiteSpace(_vm.NoResultsMessage))
                    MessageBox.Show(_vm.NoResultsMessage, "Rezultati", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtName.Clear();
            txtStreet.Clear();
            cmbCity.SelectedIndex = -1;
            _vm.Reset();
            lstDistricts.ItemsSource = null;
            txtResultCount.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Collapsed;
            pnlPlaceholder.Visibility = Visibility.Visible;
        }

        // Ovo ostaje da ne puca kompajler (stari event handler naziv)
        private void dgDistricts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstDistricts.SelectedItem is RegisterDistrictDto selected)
                _vm.SelectDistrict(selected);
        }

        // ── District details ─────────────────────────────────────────────────

        private void OnDistrictSelected(RegisterDistrictDto? district)
        {
            if (district == null)
            {
                pnlDetails.Visibility = Visibility.Collapsed;
                pnlPlaceholder.Visibility = Visibility.Visible;
                return;
            }

            txtDistrictName.Text = district.Name;
            txtDistrictDescription.Text = district.Description;
            txtLocation.Text = $"{district.CityName}, {district.CountryName}";
            lvStreets.ItemsSource = district.Streets;

            _imagePaths = district.ImagePaths ?? new System.Collections.Generic.List<string>();
            _currentImageIndex = 0;
            icImages.ItemsSource = _imagePaths;
            ShowCurrentImage();

            txtMembershipStatus.Text = string.Empty;
            pnlDetails.Visibility = Visibility.Visible;
            pnlPlaceholder.Visibility = Visibility.Collapsed;
        }

        // ── Image navigation ─────────────────────────────────────────────────

        private void ShowCurrentImage()
        {
            if (_imagePaths.Count == 0)
            {
                ShowPlaceholder();
                txtImageCounter.Text = "Nema slika";
                btnPrevImage.IsEnabled = false;
                btnNextImage.IsEnabled = false;
                return;
            }

            string rawPath = _imagePaths[_currentImageIndex];
            string resolvedPath = rawPath;

            try
            {
                // Pokušaj različite lokacije redom
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var kandidati = new[]
                {
                    Path.IsPathRooted(rawPath) ? rawPath : Path.GetFullPath(Path.Combine(baseDir, rawPath)),
                    Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", rawPath)),
                    Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", rawPath)),
                    Path.GetFullPath(rawPath)
                };

                resolvedPath = kandidati.FirstOrDefault(File.Exists) ?? string.Empty;

                if (string.IsNullOrEmpty(resolvedPath))
                {
                    // Slika nije pronađena - prikaži placeholder
                    ShowPlaceholder();
                    txtImageCounter.Text = $"{_currentImageIndex + 1} / {_imagePaths.Count}";
                    btnPrevImage.IsEnabled = _imagePaths.Count > 1;
                    btnNextImage.IsEnabled = _imagePaths.Count > 1;
                    return;
                }

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(resolvedPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                imgCurrent.Source = bitmap;
            }
            catch
            {
                ShowPlaceholder();
            }

            txtImageCounter.Text = $"{_currentImageIndex + 1} / {_imagePaths.Count}";
            btnPrevImage.IsEnabled = _imagePaths.Count > 1;
            btnNextImage.IsEnabled = _imagePaths.Count > 1;
        }

        private void ShowPlaceholder()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var lokacije = new[]
                {
                    Path.GetFullPath(Path.Combine(baseDir, "Images", "Districts", "district_placeholder.png")),
                    Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Images", "Districts", "district_placeholder.png")),
                };
                string? path = lokacije.FirstOrDefault(File.Exists);
                if (path != null)
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.UriSource = new Uri(path, UriKind.Absolute);
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    imgCurrent.Source = bmp;
                    return;
                }
            }
            catch { }
            imgCurrent.Source = null;
        }

        private void btnPrevImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            _currentImageIndex = (_currentImageIndex - 1 + _imagePaths.Count) % _imagePaths.Count;
            ShowCurrentImage();
        }

        private void btnNextImage_Click(object sender, RoutedEventArgs e)
        {
            if (_imagePaths.Count == 0) return;
            _currentImageIndex = (_currentImageIndex + 1) % _imagePaths.Count;
            ShowCurrentImage();
        }

        // ── Join district ────────────────────────────────────────────────────

        private void btnJoinDistrict_Click(object sender, RoutedEventArgs e)
        {
            if (_vm.SelectedDistrict == null)
            {
                MessageBox.Show("Molimo izaberite kvart.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            btnJoinDistrict.IsEnabled = false;
            try
            {
                _vm.JoinCommand.Execute(null);
                txtMembershipStatus.Text = _vm.StatusMessage;

                if (!string.IsNullOrWhiteSpace(_vm.ErrorMessage))
                    MessageBox.Show(_vm.ErrorMessage, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                else if (_vm.IsJoinSuccess)
                    MessageBox.Show($"Uspešno ste učlanjeni u kvart '{_vm.SelectedDistrict?.Name}'!",
                        "Uspešno", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            finally { btnJoinDistrict.IsEnabled = true; }
        }

        // ── Navigation ───────────────────────────────────────────────────────

        private void OnNavigateToMyRequests()
        {
            var ans = MessageBox.Show(
                _vm.StatusMessage + "\n\nŽelite li da pogledate svoje zahteve?",
                "Zahtev kreiran", MessageBoxButton.YesNo, MessageBoxImage.Information);

            if (ans == MessageBoxResult.Yes)
            {
                var sp = App.ServiceProvider;
                NavigationService?.Navigate(new MyRequestsPage(
                    sp.GetRequiredService<IDistrictAccessRequestService>(),
                    sp.GetRequiredService<ICitizenService>(),
                    _vm.CitizenId));
            }
        }
    }
}
