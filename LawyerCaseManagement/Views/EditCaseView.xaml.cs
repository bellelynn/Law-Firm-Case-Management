using System;
using System.Windows;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Data;

namespace LawyerCaseManagement.Views
{

    public partial class EditCaseView : Window
    {
        private readonly Case _case;
        private readonly Lawyer _currentLawyer;
        private readonly ICaseService _caseService;
        private readonly IActivityLogService _activityLogService;  

        public EditCaseView(Case caseToEdit, Lawyer currentLawyer)
        {
            InitializeComponent();

            _case = caseToEdit;
            _currentLawyer = currentLawyer;
            _caseService = new CaseService(FileStorageHelper.CasesFile);
            _activityLogService = new ActivityLogService(FileStorageHelper.ActivityLogsFile);  // ✅ 初始化服务

            LoadCaseData();
        }


        //Load case data into the form

        private void LoadCaseData()
        {
            TxtTitle.Text = _case.Title;
            TxtDescription.Text = _case.Description;

            // Set case type
            foreach (var item in CmbCaseType.Items)
            {
                if (item.ToString().Contains(_case.CaseType))
                {
                    CmbCaseType.SelectedItem = item;
                    break;
                }
            }

            // Set status
            foreach (var item in CmbStatus.Items)
            {
                if (item.ToString().Contains(_case.Status))
                {
                    CmbStatus.SelectedItem = item;
                    break;
                }
            }
        }


        // Save button click event
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Store original values for comparison
                string originalTitle = _case.Title;
                string originalDescription = _case.Description;
                string originalStatus = _case.Status;
                string originalCaseType = _case.CaseType;

                // Validate input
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

                // Update case object
                _case.Title = TxtTitle.Text.Trim();
                _case.Description = TxtDescription.Text.Trim();
                _case.CaseType = (CmbCaseType.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();
                _case.Status = (CmbStatus.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString();

                // Save changes
                if (_caseService.UpdateCase(_case))
                {
                    // Cenerate log description based on changes
                    string logDescription = GenerateLogDescription(
                        originalTitle, originalDescription, originalStatus, originalCaseType);

                    // Add activity log entry
                    AddActivityLog("Updated", logDescription);

                    MessageBox.Show("Case updated successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update case.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating case: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Cenerate log description based on changes
        private string GenerateLogDescription(string originalTitle, string originalDescription,
            string originalStatus, string originalCaseType)
        {
            var changes = new System.Collections.Generic.List<string>();

            // Check title change
            if (originalTitle != _case.Title)
            {
                changes.Add($"Title changed from '{originalTitle}' to '{_case.Title}'");
            }

            // Check status change
            if (originalStatus != _case.Status)
            {
                changes.Add($"Status changed from '{originalStatus}' to '{_case.Status}'");
            }

            // Check case type change
            if (originalCaseType != _case.CaseType)
            {
                changes.Add($"Case Type changed from '{originalCaseType}' to '{_case.CaseType}'");
            }

            // Check description change
            if (originalDescription != _case.Description)
            {
                changes.Add("Description updated");
            }

            // If changes list is empty, indicate no changes were made
            if (changes.Count > 0)
            {
                return string.Join("; ", changes);
            }
            else
            {
                return "Case information reviewed (no changes made)";
            }
        }

  
        // Add activity log entry
        private void AddActivityLog(string action, string description)
        {
            try
            {
                var log = new ActivityLog
                {
                    CaseId = _case.CaseId,
                    Action = action,
                    Description = description,
                    PerformedBy = _currentLawyer.Name,
                    Timestamp = DateTime.Now
                };

                _activityLogService.AddLog(log);
            }
            catch (Exception ex)
            {
                // Activity log failure should not block main operation
                MessageBox.Show($"Warning: Failed to add activity log: {ex.Message}", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        // Cancel button click event
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to cancel? Any unsaved changes will be lost.",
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