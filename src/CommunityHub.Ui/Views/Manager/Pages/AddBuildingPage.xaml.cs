using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Manager;
using System.Collections.Generic;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AddBuildingPage.xaml
    /// </summary>
    public partial class AddBuildingPage : Page
    {
        private static readonly Regex _numberOnly = new(@"^[0-9]+");
        private List<string> _selectedImages = new List<string>();

        public AddBuildingPage(AddBuildingViewModel viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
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

        /// <summary>
        /// Rebuild the floor rows whenever the number-of-floors field changes.
        /// Each floor row is styled consistently with the rest of the form:
        /// a SemiBold label above a WrapPanel of apartment-number TextBoxes.
        /// </summary>
        private void NumberOfFloorsTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FloorsPanel == null) return;

            FloorsPanel.Children.Clear();

            if (!int.TryParse(NumberOfFloorsTextBox.Text, out int floors) || floors <= 0)
                return;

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
        }

        /// <summary>
        /// Open a multi-select image dialog and display thumbnails in the gallery.
        /// This handler is bound to the "Dodaj slike" button (line 52 in the XAML).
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
            _selectedImages.Clear();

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

                    _selectedImages.Add(
                        System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, filePath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri učitavanju slike: {ex.Message}");
                }
            }

            ImageGalleryControl.ItemsSource = images;
            ImageGalleryBorder.Visibility = images.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var floors = ExtractFloorApartmentDtoInfo();

            if (this.DataContext is AddBuildingViewModel viewModel
                && viewModel.RegisterCommand.CanExecute(null))
            {
                viewModel.RegisterCommand.Execute(new object[] { floors, _selectedImages });
            }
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
