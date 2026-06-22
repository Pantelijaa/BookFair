using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Manager;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AddBuildingPage.xaml
    /// </summary>
    public partial class AddBuildingPage : Page
    {
        private static readonly Regex _numberOnly = new(@"^[0-9]+");
        private AddBuildingViewModel ViewModel => (AddBuildingViewModel)DataContext;

        public AddBuildingPage(AddBuildingViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
            viewModel.CancelConfirmed += () => NavigationService?.GoBack();
        }

        /// <summary>Prevent non-numeric input into TextBox.</summary>
        private void NumberTextInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberOnly.IsMatch(e.Text);
        }

        /// <summary>Prevent spaces from being entered into TextBox.</summary>
        private void NumberTextInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        /// <summary>Prevent pasting non-numeric content into TextBox.</summary>
        private void NumberTextInput_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                var text = (string)e.DataObject.GetData(typeof(string));
                if (!_numberOnly.IsMatch(text))
                    e.CancelCommand();
            }
        }

        private void NumberOfFloorsTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FloorsPanel == null) return;

            FloorsPanel.Children.Clear();

            if (!int.TryParse(NumberOfFloorsTextBox.Text, out int floors) || floors <= 0)
            {
                ViewModel.SetFloors(new List<FloorDto>());
                return;
            }

            for (int i = 0; i < floors; i++)
            {
                var label = new TextBlock
                {
                    Text = $"Sprat {i + 1} – brojevi stanova *",
                    FontWeight = FontWeights.SemiBold,
                    FontSize = 14,
                    Margin = new Thickness(0, 0, 0, 5)
                };

                var roomsWrap = new WrapPanel
                {
                    Orientation = Orientation.Horizontal,
                };

                AddRoomTextBox(roomsWrap);

                var floorSection = new StackPanel
                {
                    Margin = new Thickness(0, 0, 0, 15)
                };
                floorSection.Children.Add(label);
                floorSection.Children.Add(roomsWrap);

                FloorsPanel.Children.Add(floorSection);
            }

            SyncFloorsToViewModel();
        }

        private void AddRoomTextBox(Panel parentPanel)
        {
            var textBox = new TextBox
            {
                Width = 50,
                Height = 35,
                Margin = new Thickness(0, 0, 8, 8),
                BorderBrush = System.Windows.Media.Brushes.Black,
                BorderThickness = new Thickness(1.5),
                Padding = new Thickness(5, 0, 5, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };

            textBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            textBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(textBox, NumberTextInput_Pasting);
            textBox.TextChanged += RoomTextBox_TextChanged;

            parentPanel.Children.Add(textBox);
        }

        private void RoomTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox) return;
            if (textBox.Parent is not Panel panel) return;

            int index = panel.Children.IndexOf(textBox);
            bool isLast = index == panel.Children.Count - 1;

            if (!string.IsNullOrEmpty(textBox.Text) && isLast)
            {
                AddRoomTextBox(panel);
            }
            else if (string.IsNullOrEmpty(textBox.Text) && !isLast)
            {
                panel.Children.Remove(textBox);
            }

            SyncFloorsToViewModel();
        }

        /// <summary>
        /// Open a multi-select image dialog and display thumbnails in the gallery.
        /// This handler is bound to the "Dodaj slike" button.
        /// </summary>
        private void SelectMultipleImagesButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp",
                Title = "Odaberi slike"
            };

            if (dialog.ShowDialog() == true)
                ProcessSelectedImages(dialog.FileNames);
        }

        private void ProcessSelectedImages(string[] filePaths)
        {
            var images = new List<BitmapImage>();
            var imagePaths = new List<string>();

            foreach (string filePath in filePaths)
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(filePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    images.Add(bitmap);

                    imagePaths.Add(
                        System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, filePath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri učitavanju slike: {ex.Message}");
                }
            }

            ImageGalleryControl.ItemsSource = images;
            ImageGalleryBorder.Visibility = images.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

            ViewModel.SetImages(imagePaths);
        }

        /// <summary>
        /// Extracts floor/apartment data from the dynamic FloorsPanel UI and pushes it
        /// into the ViewModel so RegisterCommand can access it without a parameter.
        /// </summary>
        private void SyncFloorsToViewModel()
        {
            ViewModel.SetFloors(ExtractFloorApartmentDtoInfo());
        }

        private List<FloorDto> ExtractFloorApartmentDtoInfo()
        {
            var floors = new List<FloorDto>();
            int floorNumber = 1;

            if (FloorsPanel == null) return floors;

            // Each child of FloorsPanel is a StackPanel (label + WrapPanel)
            foreach (StackPanel floorSection in FloorsPanel.Children)
            {
                var apartmentsOnFloor = new List<int>();

                // Second child is the WrapPanel containing apartment TextBoxes
                if (floorSection.Children.Count > 1
                    && floorSection.Children[1] is WrapPanel roomsPanel)
                {
                    foreach (var child in roomsPanel.Children)
                    {
                        if (child is TextBox tb && int.TryParse(tb.Text, out int roomNumber))
                            apartmentsOnFloor.Add(roomNumber);
                    }
                }

                floors.Add(new FloorDto
                {
                    Number = floorNumber,
                    ApartmentNumbers = apartmentsOnFloor
                });

                floorNumber++;
            }

            return floors;
        }
    }
}
