using System;
using System.Windows;
using System.Windows.Controls;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Data;

namespace LawyerCaseManagement
{
    public partial class CreateCaseView : Window
    {
        private readonly Lawyer _currentLawyer;
        private readonly ICaseService _caseService;
        private readonly IActivityLogService _activityLogService;  

        public CreateCaseView(Lawyer currentLawyer)
        {
            InitializeComponent();
            // Initialize services

            _currentLawyer = currentLawyer;
            _caseService = new CaseService(FileStorageHelper.CasesFile);
            _activityLogService = new ActivityLogService(FileStorageHelper.ActivityLogsFile);  
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Check input validity
                if (string.IsNullOrWhiteSpace(TxtTitle.Text))
                {
                    MessageBox.Show("Please enter a case title.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CmbCaseType.SelectedItem == null)
                {
                    MessageBox.Show("Please select a case type.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CmbStatus.SelectedItem == null)
                {
                    MessageBox.Show("Please select a status.", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create new case object
                var newCase = new Case
                {
                    Title = TxtTitle.Text.Trim(),
                    Description = TxtDescription.Text.Trim(),
                    CaseType = (CmbCaseType.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    Status = (CmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    LawyerId = _currentLawyer.LawyerId.ToString(),
                    LawyerName = _currentLawyer.Name,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                // Save the new case
                if (_caseService.CreateCase(newCase))
                {
                    // Create activity log
                    var log = new ActivityLog
                    {
                        CaseId = newCase.CaseId,
                        Action = "Created",
                        Description = $"Case created by {_currentLawyer.Name}",
                        PerformedBy = _currentLawyer.Name,
                        Timestamp = DateTime.Now
                    };

                    _activityLogService.AddLog(log);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to create case.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating case: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Confirm cancellation
            var result = MessageBox.Show(
                "Are you sure you want to cancel?",
                "Confirm Cancel",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }
    }
}