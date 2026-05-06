using CommunityHub.Ui.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Controls;

namespace CommunityHub.Ui.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private Frame _frame;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void SetFrame(Frame frame)
        {
            _frame = frame;
        }

        public void NavigateTo(Type type)
        {
            if (_frame == null)
                throw new InvalidOperationException("Frame is not set. Please call SetFrame before navigating.");
            var page = _serviceProvider.GetRequiredService(type);
            _frame.Navigate(page);
        }

        public void NavigateToWithData<TPage, TData>(Action<TPage, TData> initializer, TData data) where TPage : Page
        {
            if (_frame == null)
                throw new InvalidOperationException("Frame is not set. Please call SetFrame before navigating.");
            var page = _serviceProvider.GetRequiredService<TPage>();
            initializer(page, data);
            _frame.Navigate(page);
        }
    }
}
