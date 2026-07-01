using CommunityHub.Ui.ViewModels.Manager;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Manager.Pages
{
    /// <summary>
    /// Interaction logic for AssemblyReportPage.xaml
    /// </summary>
    public partial class AssemblyReportPage : Page
    {
        public AssemblyReportPage(AssemblyReportViewModel assemblyReportViewModel)
        {
            InitializeComponent();
            DataContext = assemblyReportViewModel;
        }
    }
}
