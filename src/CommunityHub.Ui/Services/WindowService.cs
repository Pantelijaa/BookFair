using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CommunityHub.Ui.Services.Interfaces;

namespace CommunityHub.Ui.Services
{
    public class WindowService : IWindowService
    {
        private readonly IServiceProvider _serviceProvider;

        public WindowService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void ShowWindow<TWindow>() where TWindow : Window
        {
            var window = _serviceProvider.GetRequiredService<TWindow>();
            window.Show();
        }

        public void CloseWindow(Window? window)
        {
            window?.Close();
        }
    }
}