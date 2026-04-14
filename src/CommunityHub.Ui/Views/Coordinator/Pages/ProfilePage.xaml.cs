using System.Collections.ObjectModel;
using System.Windows.Controls;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using Microsoft.Extensions.DependencyInjection;


namespace CommunityHub.Ui.Views.Coordinator.Pages;

public partial class ProfilePage : Page
{
    private readonly IUserService _userService;
    private readonly long _userId;
    private User _user;
    //private ObservableCollection<Post> _posts;

    public ProfilePage(long userId)
    {
        InitializeComponent();
        _userId = userId;
        _userService = ServiceProviderServiceExtensions.GetRequiredService<IUserService>(App.ServiceProvider);
        LoadUser();
    }

    private void LoadUser()
    {
        User? user = _userService.GetById(_userId);
        if (user == null)
        {
            return;
        }

        _user = user;
        /*_posts = new ObservableCollection<Post>(_user.Posts ?? []);
        PostsItemsControl.ItemsSource = _posts;*/
    }

    private void NewPostButton_Click(object sender, System.Windows.RoutedEventArgs e)
    {
       /* CreatePostWindow createPostWindow = new CreatePostWindow(_userId);
        if (createPostWindow.ShowDialog() == true && createPostWindow.CreatedPost != null)
        {
            _user.AddPost(createPostWindow.CreatedPost);
            _posts.Add(createPostWindow.CreatedPost);
        }*/
    }
}
