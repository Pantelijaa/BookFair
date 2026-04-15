using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Servicer;

public partial class ForumListWindow : Window
{
    private readonly long _serviceProviderId;
    private readonly IForumService _forumService;
    private readonly ObservableCollection<ForumListItemDto> _forums;

    public ForumListWindow(long serviceProviderId)
    {
        InitializeComponent();
        _serviceProviderId = serviceProviderId;
        _forumService = App.ServiceProvider.GetRequiredService<IForumService>();
        _forums = new ObservableCollection<ForumListItemDto>();
        ForumsListBox.ItemsSource = _forums;
        LoadForums();
    }

    private void LoadForums()
    {
        ReplaceForums(_forumService.GetVisibleForums(_serviceProviderId));
    }

    private void ReplaceForums(List<ForumListItemDto> forums)
    {
        _forums.Clear();
        foreach (ForumListItemDto forum in forums)
        {
            _forums.Add(forum);
        }
    }

    private void SearchButton_Click(object sender, RoutedEventArgs e)
    {
        List<ForumListItemDto> forums = _forumService.Search(TitleSearchTextBox.Text.Trim(), DescriptionSearchTextBox.Text.Trim(), _serviceProviderId);
        ReplaceForums(forums);
    }

    private void NewForumButton_Click(object sender, RoutedEventArgs e)
    {
        CreateForumWindow createForumWindow = new(_serviceProviderId);
        bool? result = createForumWindow.ShowDialog();
        if (result == true && createForumWindow.ForumCreated)
        {
            LoadForums();
        }
    }

    private void ForumsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ForumsListBox.SelectedItem is not ForumListItemDto selectedForum)
        {
            return;
        }

        ForumDetailsWindow detailsWindow = new(_serviceProviderId, selectedForum.Id);
        detailsWindow.Show();
        Close();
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
}
