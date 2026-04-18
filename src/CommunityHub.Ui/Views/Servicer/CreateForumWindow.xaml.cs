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

        if (!TryBuildForumDto(out CreateForumDto? dto, out string errorMessage))
        {
            ShowValidation(errorMessage);
            return;
        }

        _forumService.CreateForum(dto!, _serviceProviderId);
        ForumCreated = true;
        DialogResult = true;
    }

    private bool TryBuildForumDto(out CreateForumDto? dto, out string errorMessage)
    {
        dto = null;
        errorMessage = string.Empty;

        string title = TitleTextBox.Text.Trim();
        string description = DescriptionTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
        {
            errorMessage = "Naslov i opis su obavezni.";
            return false;
        }

        dto = new CreateForumDto
        {
            Title = title,
            Description = description
        };

        return true;
    }

    private void ShowValidation(string message)
    {
        ValidationTextBlock.Text = message;
        ValidationTextBlock.Visibility = Visibility.Visible;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
