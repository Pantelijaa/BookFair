using CommunityHub.Ui.ViewModels.Manager;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.Converters;


namespace CommunityHub.Ui.Views.Manager.Pages
{
    public partial class InspectBuildingsPage : Page
    {
        private readonly InspectBuildingsViewModel _viewModel;
        private readonly StringToImageSourceConverter _imgConverter = new();

        private List<string> _currentImages = new();
        private int _currentIndex;

        private static readonly SolidColorBrush DotActive  = new(Colors.White);
        private static readonly SolidColorBrush DotInactive = new(Color.FromArgb(120, 255, 255, 255));

        public InspectBuildingsPage(InspectBuildingsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel;

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.SelectedBuilding))
                LoadGallery(_viewModel.SelectedBuilding?.ImagePaths);
        }

        private void LoadGallery(List<string>? paths)
        {
            _currentImages = paths ?? new List<string>();
            _currentIndex = 0;

            bool hasImages = _currentImages.Count > 0;
            GalleryContainer.Visibility = hasImages ? Visibility.Visible : Visibility.Collapsed;
            GalleryEmpty.Visibility     = hasImages ? Visibility.Collapsed : Visibility.Visible;

            if (!hasImages) return;

            BuildDots();
            ShowImage(_currentIndex);
            UpdateArrows();
        }

        private void BuildDots()
        {
            var dots = new ObservableCollection<SolidColorBrush>();
            for (int i = 0; i < _currentImages.Count; i++)
                dots.Add(i == 0 ? DotActive : DotInactive);
            GalleryDots.ItemsSource = dots;
        }

        private void ShowImage(int index)
        {
            if (_currentImages.Count == 0) return;

            string path = _currentImages[index];
            GalleryImage.Source = _imgConverter.Convert(path, typeof(ImageSource), null!, null!) as ImageSource;

            if (GalleryDots.ItemsSource is ObservableCollection<SolidColorBrush> dots)
            {
                for (int i = 0; i < dots.Count; i++)
                {
                    var color = i == index ? DotActive : DotInactive;
                    dots[i] = color;
                }

                GalleryDots.ItemsSource = null;
                GalleryDots.ItemsSource = dots;
            }
        }

        private void UpdateArrows()
        {
            GalleryPrevButton.Visibility = _currentIndex > 0
                ? Visibility.Visible : Visibility.Hidden;
            GalleryNextButton.Visibility = _currentIndex < _currentImages.Count - 1
                ? Visibility.Visible : Visibility.Hidden;
        }

        private void GalleryPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_currentIndex <= 0) return;
            _currentIndex--;
            ShowImage(_currentIndex);
            UpdateArrows();
        }

        private void GalleryNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentIndex >= _currentImages.Count - 1) return;
            _currentIndex++;
            ShowImage(_currentIndex);
            UpdateArrows();
        }

        private void RoomCalendar_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Calendar calendar && calendar.DataContext is SharedRoomDto sharedRoom)
            {
                calendar.BlackoutDates.Clear();
                foreach (var booking in sharedRoom.Bookings)
                {
                    if (DateTime.TryParse(booking.StartDate, out DateTime start) && DateTime.TryParse(booking.EndDate, out DateTime end))
                    {
                        calendar.BlackoutDates.Add(new CalendarDateRange(start, end));
                    }
                }
            }
        }

        public void InitializeData(long buildingId)
        {
            _viewModel.SelectedBuilding = _viewModel.Buildings.FirstOrDefault(b => b.Id == buildingId) ?? _viewModel.Buildings.FirstOrDefault();
        }
    }
}
