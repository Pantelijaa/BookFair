using System.Collections.ObjectModel;
using System.Windows;
using CommunityHub.Application.Database.Repositories;
using CommunityHub.Application.Domain;
using CommunityHub.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityHub.Ui.Views.Coordinator;

public partial class ProfileWindow : Window
{
    private readonly IUserService _userService;

    private readonly long _userId;
    private User _user;
    private ObservableCollection<Post> _posts;

    public ProfileWindow(long userId)
    {
        InitializeComponent();
        _userId = userId;
        _userService = ServiceProviderServiceExtensions.GetRequiredService<IUserService>(App.ServiceProvider);
        LoadUser();
    }

    private void LoadUser()
    {
        User? user = _userService.GetWithPosts(_userId);
        if (user == null)
        {
            MessageBox.Show("Korisnik nije pronađen.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            Close();
            return;
        }

        _user = user;
        UserInfoTextBlock.Text = $"{_user.Name} {_user.Surname} ({_user.BirthDay.ToString("dd.MM.yyyy.")}) {_user.Role.ToString()}";

        _posts = new ObservableCollection<Post>(_user.Posts ?? []);
        PostsItemsControl.ItemsSource = _posts;
    }

    private void NewPostButton_Click(object sender, RoutedEventArgs e)
    {
        CreatePostWindow createPostWindow = new CreatePostWindow(_userId);
        if (createPostWindow.ShowDialog() == true && createPostWindow.CreatedPost != null)
        {
            _user.AddPost(createPostWindow.CreatedPost);
            _posts.Add(createPostWindow.CreatedPost);
        }
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        HomeWindow homeWindow = new HomeWindow(_userId);
        homeWindow.Show();
        this.Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LogInForm loginForm = ServiceProviderServiceExtensions.GetRequiredService<LogInForm>(App.ServiceProvider);
        loginForm.Show();
        this.Close();
    }
}
