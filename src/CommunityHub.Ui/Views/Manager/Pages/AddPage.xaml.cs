using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        private static readonly Regex _numberOnly = new Regex("^[0-9]+");
        public AddPage()
        {
            InitializeComponent();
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
            if (e.DataObject.GetDataPresent(typeof(String)))
            {
                var text = (String)e.DataObject.GetData(typeof(String));
                if (!_numberOnly.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }

        }

        /// <summary>
        /// Change avaialbe floor inputs based on number of floors input.
        /// </summary>
        private void NumberOfFloorsTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FloorsPanel == null) return;
            FloorsPanel.Children.Clear();
            if (int.TryParse(NumberOfFloorsTextBox.Text, out int floors) && floors > 0)
            {
                for (int i = 0; i < floors; i++)
                {
                    var floorPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };

                    var textBlock = new TextBlock { Text = $"Floor {i + 1}: ", VerticalAlignment = VerticalAlignment.Top, Width = 100, Margin = new Thickness(0, 0, 10, 0) };
                    floorPanel.Children.Add(textBlock);

                    var roomsPanel = new WrapPanel { Orientation = Orientation.Horizontal, MaxWidth = 200 };
                    floorPanel.Children.Add(roomsPanel);

                    AddRoomTextBox(roomsPanel);

                    FloorsPanel.Children.Add(floorPanel);
                }
            }
        }

        private void AddRoomTextBox(Panel parentPanel)
        {
            var textBox = new TextBox { Width = 25, Margin = new Thickness(0, 0, 5, 5) };
            textBox.PreviewTextInput += NumberTextInput_PreviewTextInput;
            textBox.PreviewKeyDown += NumberTextInput_PreviewKeyDown;
            DataObject.AddPastingHandler(textBox, NumberTextInput_Pasting);
            textBox.TextChanged += RoomTextBox_TextChanged;
            parentPanel.Children.Add(textBox);
        }

        private void RoomTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as TextBox;
            if (textBox == null) return;

            var panel = textBox.Parent as Panel;
            if (panel == null) return;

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
    }
}
