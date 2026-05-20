using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Ui.ViewModels.Coordinator;
using Microsoft.Extensions.DependencyInjection;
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
using System.Windows.Shapes;

namespace CommunityHub.Ui.Views.Coordinator.Pages
{
    /// <summary>
    /// Interaction logic for VotingDialog.xaml
    /// </summary>
    public partial class VotingDialog : Window
    {
        public VotingDialog(MeetingVotingResultDto meeting, long coordinatorId, bool isWinnerVote)
        {
            InitializeComponent();
            var districtMeetingService = App.ServiceProvider.GetRequiredService<IDistrictMeetingService>();
            var viewModel = new VotingDialogViewModel(districtMeetingService, meeting, isWinnerVote);
            this.DataContext = viewModel;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
