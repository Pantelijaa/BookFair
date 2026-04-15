using System.Windows;
using System.Windows.Controls;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Servicer;

public partial class ForumDetailsWindow : Window
{
    private readonly long _serviceProviderId;
    private readonly long _forumId;
    private readonly IForumService _forumService;

    public ForumDetailsWindow(long serviceProviderId, long forumId)
    {
        InitializeComponent();
        _serviceProviderId = serviceProviderId;
        _forumId = forumId;
        _forumService = App.ServiceProvider.GetRequiredService<IForumService>();
        LoadForum();
    }

    private void LoadForum()
    {
        ForumDetailsDto? forum = _forumService.GetDetails(_forumId, _serviceProviderId);
        if (forum == null)
        {
            MessageBox.Show("Forum nije pronađen.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            ForumsButton_Click(this, new RoutedEventArgs());
            return;
        }

        TitleTextBlock.Text = forum.Title;
        DescriptionTextBlock.Text = forum.Description;
        InfoTextBlock.Text = $"{forum.CreatorName} | {forum.CreationTime:dd.MM.yyyy. HH:mm} | {forum.Status}";
        CloseForumButton.Visibility = forum.CanClose && forum.Status == "Otvoren" ? Visibility.Visible : Visibility.Collapsed;
        CommentsItemsControl.ItemsSource = forum.Comments;
    }

    private void AddCommentButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationTextBlock.Visibility = Visibility.Collapsed;

        if (string.IsNullOrWhiteSpace(CommentTextBox.Text))
        {
            ValidationTextBlock.Text = "Komentar ne sme biti prazan.";
            ValidationTextBlock.Visibility = Visibility.Visible;
            return;
        }

        try
        {
            _forumService.AddComment(_forumId, _serviceProviderId, CommentTextBox.Text.Trim());
            CommentTextBox.Clear();
            LoadForum();
        }
        catch (Exception ex)
        {
            ValidationTextBlock.Text = ex.Message;
            ValidationTextBlock.Visibility = Visibility.Visible;
        }
    }

    private void LikeButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleReaction(sender, true);
    }

    private void DislikeButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleReaction(sender, false);
    }

    private void ToggleReaction(object sender, bool isLike)
    {
        if (sender is not Button button || button.Tag == null)
        {
            return;
        }

        long commentId = Convert.ToInt64(button.Tag);
        _forumService.ToggleReaction(commentId, _serviceProviderId, isLike);
        LoadForum();
    }

    private void CloseForumButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _forumService.CloseForum(_forumId, _serviceProviderId);
            LoadForum();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        HomeWindow homeWindow = new(_serviceProviderId);
        homeWindow.Show();
        Close();
    }

    private void ServiceRegistrationButton_Click(object sender, RoutedEventArgs e)
    {
        ServiceRegistrationWindow window = new(_serviceProviderId);
        window.Show();
        Close();
    }

    private void ForumsButton_Click(object sender, RoutedEventArgs e)
    {
        ForumListWindow window = new(_serviceProviderId);
        window.Show();
        Close();
    }
}
