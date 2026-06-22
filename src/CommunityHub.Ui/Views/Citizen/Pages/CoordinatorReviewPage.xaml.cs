using System;
using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Citizen;
using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Citizen.Pages
{
    public partial class CoordinatorReviewPage : Page
    {
        private CoordinatorReviewViewModel _vm = null!;
        private readonly ITooltipHelpService _tooltipHelpService;

        public CoordinatorReviewPage(long userId)
        {
            InitializeComponent();

            var reviewService = App.ServiceProvider.GetRequiredService<ICoordinatorReviewService>();
            var citizenService = App.ServiceProvider.GetRequiredService<ICitizenService>();

            _vm = new CoordinatorReviewViewModel(reviewService, citizenService, userId);
            DataContext = _vm;

            // Kada VM resetuje ocenu na 0 (npr. posle uspešnog submit-a), odznači sve RadioButton-e
            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(_vm.NewRating) && _vm.NewRating == 0)
                    ClearRatingSelection();
            };

            _tooltipHelpService = App.ServiceProvider.GetRequiredService<ITooltipHelpService>();
            _tooltipHelpService.Changed += OnTooltipHelpChanged;
            Unloaded += (_, _) => _tooltipHelpService.Changed -= OnTooltipHelpChanged;
            UpdateTooltipIcons();
        }

        private void ClearRatingSelection()
        {
            rb1.IsChecked = false;
            rb2.IsChecked = false;
            rb3.IsChecked = false;
            rb4.IsChecked = false;
            rb5.IsChecked = false;
        }

        private void OnTooltipHelpChanged(object? sender, EventArgs e) => UpdateTooltipIcons();

        private void UpdateTooltipIcons()
        {
            var vis = _tooltipHelpService.IsEnabled ? Visibility.Visible : Visibility.Collapsed;
            if (iconReviewHelp != null) iconReviewHelp.Visibility = vis;
        }

        private void Rating_Click(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && int.TryParse(rb.Tag?.ToString(), out int rating))
                _vm.NewRating = rating;
        }
    }
}
