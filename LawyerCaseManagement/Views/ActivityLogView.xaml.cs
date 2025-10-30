using System;
using System.Windows;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Data;

namespace LawyerCaseManagement.Views
{

    // ActivityLogView.xaml interaction logic
    public partial class ActivityLogView : Window
    {
        private readonly Case _case;
        private readonly Lawyer _currentLawyer;
        private readonly IActivityLogService _logService;

        public ActivityLogView(Case caseModel, Lawyer currentLawyer)
        {
            InitializeComponent();

            _case = caseModel;
            _currentLawyer = currentLawyer;
            _logService = new ActivityLogService(FileStorageHelper.ActivityLogsFile);

            LoadData();
        }


        // Load data into the view
        private void LoadData()
        {
            // display case info
            TxtCaseNumber.Text = _case.CaseNumber;
            TxtCaseTitle.Text = _case.Title;

            // Load activity logs
            LoadActivityLogs();
        }


        // Load activity logs for the case
        private void LoadActivityLogs()
        {
            try
            {
                var logs = _logService.GetLogsByCaseId(_case.CaseId);
                LogsDataGrid.ItemsSource = logs;

                if (logs.Count == 0)
                {
                    MessageBox.Show("No activity logs found for this case.", "Info",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load activity logs: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Refresh button click event
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadActivityLogs();
            MessageBox.Show("Activity logs refreshed.", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }


        // Close button click event
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}