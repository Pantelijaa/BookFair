using System.Windows;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Servicer;

public partial class CreateForumWindow : Window
{
    private readonly long _serviceProviderId;
    private readonly IForumService _forumService;

    public bool ForumCreated { get; private set; }

    public CreateForumWindow(long serviceProviderId)
    {
        InitializeComponent();
        _serviceProviderId = serviceProviderId;
        _forumService = App.ServiceProvider.GetRequiredService<IForumService>();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationTextBlock.Visibility = Visibility.Collapsed;

        if (string.IsNullOrWhiteSpace(TitleTextBox.Text) || string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
        {
            ValidationTextBlock.Text = "Naslov i opis su obavezni.";
            ValidationTextBlock.Visibility = Visibility.Visible;
            return;
        }

        CreateForumDto dto = new()
        {
            Title = TitleTextBox.Text.Trim(),
            Description = DescriptionTextBox.Text.Trim()
        };

        _forumService.CreateForum(dto, _serviceProviderId);
        ForumCreated = true;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
