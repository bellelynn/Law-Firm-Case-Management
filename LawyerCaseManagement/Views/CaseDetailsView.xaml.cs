using System;
using System.Windows;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Data;

namespace LawyerCaseManagement.Views
{
    public partial class CaseDetailsView : Window
    {
        private readonly Case _case;
        private readonly Lawyer _currentLawyer;
        private readonly ICaseService _caseService;


        /// <param name="caseToView">case to view</param>
        /// <param name="currentLawyer">current login lawyer</param>
        public CaseDetailsView(Case caseToView, Lawyer currentLawyer)
        {
            InitializeComponent();
            // Initialize fields

            _case = caseToView;
            _currentLawyer = currentLawyer;
            _caseService = new CaseService(FileStorageHelper.CasesFile);

            // Load case details
            LoadCaseDetails();

            // Check edit permission
            CheckEditPermission();
        }


        // Load case details into UI
        private void LoadCaseDetails()
        {
            try
            {
                TxtCaseId.Text = _case.CaseId.ToString();
                TxtCaseNumber.Text = _case.CaseNumber;
                TxtCaseTitle.Text = _case.Title;
                TxtCaseType.Text = _case.CaseType;
                TxtStatus.Text = _case.Status;
                TxtLawyer.Text = _case.LawyerName;
                TxtCreatedAt.Text = _case.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
                TxtUpdatedAt.Text = _case.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss");
                TxtDescription.Text = _case.Description;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load case details: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Check if the current lawyer can edit the case
        private void CheckEditPermission()
        {
            try
            {
                // Compare LawyerId to determine edit permission
                bool canEdit = _case.LawyerId == _currentLawyer.LawyerId.ToString();

                // Set Edit button state
                BtnEdit.IsEnabled = canEdit;

                // If cannot edit, show tooltip
                if (!canEdit)
                {
                    BtnEdit.ToolTip = "You can only edit cases assigned to you.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to check edit permission: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Activity Log Button click event
        private void BtnActivityLog_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var activityLogWindow = new ActivityLogView(_case, _currentLawyer);
                activityLogWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Activity Log: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Edit button click event
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var editWindow = new EditCaseView(_case, _currentLawyer);

                // ShowDialog returns true if saved
                if (editWindow.ShowDialog() == true)
                {
                    // Reload case details after editing
                    var updatedCase = _caseService.GetCaseById(_case.CaseId);

                    if (updatedCase != null)
                    {
                        // Update local case reference
                        _case.Title = updatedCase.Title;
                        _case.Description = updatedCase.Description;
                        _case.Status = updatedCase.Status;
                        _case.CaseType = updatedCase.CaseType;
                        _case.UpdatedAt = updatedCase.UpdatedAt;

                        // Reload details in UI
                        LoadCaseDetails();

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to edit case: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // Close Button click event
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}