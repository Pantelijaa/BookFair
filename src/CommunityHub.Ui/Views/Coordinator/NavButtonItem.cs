using System;
using System.Windows;
using System.Windows.Controls;

namespace CommunityHub.Ui.Views.Coordinator
{
    public class NavButtonItem : ListBoxItem
    {
        static NavButtonItem()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NavButtonItem), new FrameworkPropertyMetadata(typeof(NavButtonItem)));
        }

        public Type TargetPageType
        {
            get { return (Type)GetValue(TargetPageTypeProperty); }
            set { SetValue(TargetPageTypeProperty, value); }
        }

        public static readonly DependencyProperty TargetPageTypeProperty = DependencyProperty.Register(
            nameof(TargetPageType), 
            typeof(Type), 
            typeof(NavButtonItem), 
            new PropertyMetadata(null));

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
            nameof(Text), 
            typeof(string), 
            typeof(NavButtonItem), 
            new PropertyMetadata(string.Empty));
    }
}
