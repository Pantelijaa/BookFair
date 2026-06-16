using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Ui.ViewModels.Coordinator;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for AddDistrictPage.xaml
    /// </summary>
    public partial class AddDistrictPage : Page
    {
        private static readonly Regex _numberOnly = new(@"^[0-9]+");
        private List<string> _selectedImages = new List<string>();
        private bool _isDistrictNameValid = false;

        public AddDistrictPage(long coordinatorId)
        {
            InitializeComponent();
            var countryService = App.ServiceProvider.GetRequiredService<ICountryService>();
            var districtService = App.ServiceProvider.GetRequiredService<IDistrictService>();
            this.DataContext = new AddDistrictViewModel(countryService, districtService, coordinatorId);
            AddStreetPanel();
        }

        /// <summary>
        /// Prevent non-numeric input into TextBox. Doesn't prevent pasting and spaces.
        /// </summary>
        private void NumberTextInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberOnly.IsMatch(e.Text);
        }

        /// <summary>
        /// Prevent spaces from being entered into TextBox.
        /// </summary>
        private void NumberTextInput_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        /// <summary>
        /// Prevent pasting non-numeric content into TextBox.
        /// </summary>
        private void NumberTextInput_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                var text = (string)e.DataObject.GetData(typeof(string));
                if (!_numberOnly.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
        }

        private void DistrictNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (DistrictNameTextBox.Text.ToString().IsWhiteSpace())
            {
                districtNameError.Visibility = Visibility.Visible;
                _isDistrictNameValid = false;
            }
            else
            {
                districtNameError.Visibility = Visibility.Hidden;
                _isDistrictNameValid = true;
            }
            UpdateRegisterButtonState();
        }

        private void CountryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!CityComboBox.IsEnabled)
                CityComboBox.IsEnabled = true;
            UpdateRegisterButtonState();
        }

        private void CityComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRegisterButtonState();
        }

        /// <summary>
        /// Add a new street input panel
        /// </summary>
        private void AddStreetPanel()
        {
            var streetPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 10)
            };

            streetPanel.Children.Add(CreateLabel("Street Name: "));
            streetPanel.Children.Add(CreateStreetNameTextBox());

            streetPanel.Children.Add(CreateLabel("Start #: "));
            streetPanel.Children.Add(CreateNumberTextBox(50, new Thickness(0, 0, 10, 0)));

            streetPanel.Children.Add(CreateLabel("End #: "));
            streetPanel.Children.Add(CreateNumberTextBox(50));

            StreetsPanel.Children.Add(streetPanel);
        }

        private TextBlock CreateLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0)
            };
        }

        private TextBox CreateStreetNameTextBox()
        {
            return CreateStyledTextBox(width: 150, margin: new Thickness(0, 0, 10, 0), isNumeric: false);
        }

        private TextBox CreateNumberTextBox(double width = 50, Thickness? margin = null)
        {
            return CreateStyledTextBox(width: width, margin: margin ?? new Thickness(0, 0, 10, 0), isNumeric: true);
        }

        private TextBox CreateStyledTextBox(double width, Thickness margin, bool isNumeric)
        {
            var textBox = new TextBox
            {
                Width = width,
                Margin = margin,
                Padding = new Thickness(8),
                Height = 32,
                VerticalContentAlignment = VerticalAlignment.Center
            };

            textBox.TextChanged += StreetTextBox_TextChanged;

            if (isNumeric)
            {
                textBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
                textBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
                DataObject.AddPastingHandler(textBox, NumberTextInput_Pasting);
            }

            return textBox;
        }

        /// <summary>
        /// Handle TextChanged for street input fields
        /// </summary>
        private void StreetTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsStreetsContainerValid())
                return;

            AddNewPanelIfLastFilled(sender);
            RemoveAllEmptyNonLastPanels();
            UpdateRegisterButtonState();
        }

        private bool IsStreetsContainerValid() => StreetsPanel?.Children.Count > 0;

        private void AddNewPanelIfLastFilled(object sender)
        {
            int lastIndex = StreetsPanel.Children.Count - 1;
            var (_, _, lastEndBox) = GetStreetTextBoxes(lastIndex);

            if (IsStreetPanelFilled(lastIndex) && sender == lastEndBox)
                AddStreetPanel();
        }

        private void RemoveAllEmptyNonLastPanels()
        {
            for (int i = StreetsPanel.Children.Count - 2; i >= 0; i--)
            {
                if (IsStreetPanelEmpty(i))
                    StreetsPanel.Children.RemoveAt(i);
            }
        }

        private bool IsStreetPanelEmpty(int panelIndex)
        {
            var (name, start, end) = GetStreetTextBoxes(panelIndex);
            return string.IsNullOrWhiteSpace(name?.Text) &&
                   string.IsNullOrWhiteSpace(start?.Text) &&
                   string.IsNullOrWhiteSpace(end?.Text);
        }

        private bool IsStreetPanelFilled(int panelIndex)
        {
            var (streetNameBox, startNumberBox, endNumberBox) = GetStreetTextBoxes(panelIndex);

            return !string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                   !string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                   !string.IsNullOrWhiteSpace(endNumberBox?.Text);
        }

        private (TextBox, TextBox, TextBox) GetStreetTextBoxes(int panelIndex)
        {
            var child = StreetsPanel.Children[panelIndex];
            if (child is not StackPanel panel || panel.Children.Count < 6)
                return (null, null, null);

            return (
                panel.Children[1] as TextBox,
                panel.Children[3] as TextBox,
                panel.Children[5] as TextBox
            );
        }

        private bool IsLastStreetPanelEmpty()
        {
            if (StreetsPanel.Children.Count == 0)
                return true;

            var (streetNameBox, startNumberBox, endNumberBox) = GetStreetTextBoxes(StreetsPanel.Children.Count - 1);

            return string.IsNullOrWhiteSpace(streetNameBox?.Text) &&
                   string.IsNullOrWhiteSpace(startNumberBox?.Text) &&
                   string.IsNullOrWhiteSpace(endNumberBox?.Text);
        }

        private bool AreStreetsValid()
        {
            for (int i = 0; i < StreetsPanel.Children.Count - 1; i++)
            {
                if (!IsStreetPanelFilled(i))
                    return false;
            }
            return IsLastStreetPanelEmpty();
        }

        /// <summary>
        /// Manages selection of multiple images and displays them in gallery.
        /// </summary>
        private void SelectMultipleImagesButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp",
                Title = "Select Images"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                ProcessSelectedImages(openFileDialog.FileNames);
            }
        }

        private void ProcessSelectedImages(string[] filePaths)
        {
            List<BitmapImage> images = new List<BitmapImage>();
            _selectedImages.Clear();

            foreach (string filePath in filePaths)
            {
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(filePath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    images.Add(bitmap);

                    string relativePath = System.IO.Path.GetRelativePath(AppDomain.CurrentDomain.BaseDirectory, filePath);
                    _selectedImages.Add(relativePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}");
                }
            }

            if (this.DataContext is AddDistrictViewModel viewModel)
            {
                viewModel.SetSelectedImages(_selectedImages);
            }

            ImageGalleryControl.ItemsSource = images;
            ImageGalleryBorder.Visibility = Visibility.Visible;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var streets = ExtractStreetDtoInfo();
            if (this.DataContext is AddDistrictViewModel viewModel && viewModel.RegisterCommand.CanExecute(null))
            {
                viewModel.RegisterCommand.Execute(new object[] { streets });
            }
        }

        private List<StreetDto> ExtractStreetDtoInfo()
        {
            var streets = new List<StreetDto>();
            if (StreetsPanel != null)
            {
                foreach (StackPanel streetPanel in StreetsPanel.Children)
                {
                    int panelIndex = StreetsPanel.Children.IndexOf(streetPanel);
                    var (nameBox, startBox, endBox) = GetStreetTextBoxes(panelIndex);

                    if (!string.IsNullOrWhiteSpace(nameBox?.Text) &&
                        int.TryParse(startBox?.Text, out int startNumber) &&
                        int.TryParse(endBox?.Text, out int endNumber))
                    {
                        streets.Add(new StreetDto
                        {
                            Name = nameBox.Text.Trim(),
                            StartNumber = startNumber,
                            EndNumber = endNumber
                        });
                    }
                }
            }
            return streets;
        }

        private bool IsFormValid()
        {
            return _isDistrictNameValid &&
                   !DescriptionTextBox.Text.ToString().IsWhiteSpace() &&
                   AreStreetsValid() &&
                   CountryComboBox.SelectedItem != null &&
                   CityComboBox.SelectedItem != null;
        }

        private void UpdateRegisterButtonState()
        {
            RegisterButton.IsEnabled = IsFormValid();
        }

        private void DescriptionTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateRegisterButtonState();
        }
    }
}
