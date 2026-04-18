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

        ShowForum(forum);
    }

    private void ShowForum(ForumDetailsDto forum)
    {
        TitleTextBlock.Text = forum.Title;
        DescriptionTextBlock.Text = forum.Description;
        InfoTextBlock.Text = $"{forum.CreatorName} | {forum.CreationTime:dd.MM.yyyy. HH:mm} | {forum.Status}";
        CloseForumButton.Visibility = GetCloseButtonVisibility(forum);
        CommentsItemsControl.ItemsSource = forum.Comments;
    }

    private Visibility GetCloseButtonVisibility(ForumDetailsDto forum)
    {
        return forum.CanClose && forum.Status == "Otvoren" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void AddCommentButton_Click(object sender, RoutedEventArgs e)
    {
        ValidationTextBlock.Visibility = Visibility.Collapsed;
        string content = CommentTextBox.Text.Trim();
        if (!TryValidateComment(content, out string errorMessage))
        {
            ShowValidation(errorMessage);
            return;
        }

        TryAddComment(content);
    }

    private bool TryValidateComment(string content, out string errorMessage)
    {
        errorMessage = string.Empty;
        if (!string.IsNullOrWhiteSpace(content))
        {
            return true;
        }

        errorMessage = "Komentar ne sme biti prazan.";
        return false;
    }

    private void TryAddComment(string content)
    {
        try
        {
            _forumService.AddComment(_forumId, _serviceProviderId, content);
            CommentTextBox.Clear();
            LoadForum();
        }
        catch (Exception ex)
        {
            ShowValidation(ex.Message);
        }
    }

    private void ShowValidation(string message)
    {
        ValidationTextBlock.Text = message;
        ValidationTextBlock.Visibility = Visibility.Visible;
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
        if (!TryReadCommentId(sender, out long commentId))
        {
            return;
        }

        _forumService.ToggleReaction(commentId, _serviceProviderId, isLike);
        LoadForum();
    }

    private bool TryReadCommentId(object sender, out long commentId)
    {
        commentId = 0;
        if (sender is not Button button || button.Tag == null)
        {
            return false;
        }

        commentId = Convert.ToInt64(button.Tag);
        return true;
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
