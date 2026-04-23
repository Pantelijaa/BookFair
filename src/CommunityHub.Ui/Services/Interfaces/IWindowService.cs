using System.Windows;   

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface IWindowService
    {
        void ShowWindow<TWindow>() where TWindow : Window;
        void CloseWindow(Window? window);
    }
}