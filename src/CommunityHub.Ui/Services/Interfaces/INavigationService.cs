using System;
using System.Windows.Controls;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface INavigationService
    {
        void NavigateTo(Type type);
        void NavigateToWithData<TPage, TData>(Action<TPage, TData> initializer, TData data) where TPage : Page;
        void SetFrame(Frame frame);
    }
}
