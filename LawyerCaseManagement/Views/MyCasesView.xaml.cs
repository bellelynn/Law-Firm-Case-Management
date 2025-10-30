using LawyerCaseManagement.Data;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Views;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace LawyerCaseManagement
{

    public partial class MyCasesView : Window
    {
        private readonly Lawyer _currentLawyer;
        private readonly ICaseService _caseService;

        public MyCasesView(Lawyer currentLawyer)
        {
            InitializeComponent();

            _currentLawyer = currentLawyer;
            _caseService = new CaseService(FileStorageHelper.CasesFile);

            LoadData();
        }


        // Load data
        private void LoadData()
        {
            try
            {
                // Get all cases of the current lawyer
                var myCases = _caseService.GetMyCases(_currentLawyer.LawyerId.ToString());

                // Binding to the DataGrid
                CaseDataGrid.ItemsSource = myCases;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load cases: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// Case Search button click - return to the search page
        private void BtnCaseSearch_Click(object sender, RoutedEventArgs e)
        {
            // Close the current window and return to CaseSearchView
            var searchWindow = new CaseSearchView(_currentLawyer);
            searchWindow.Show();
            this.Close();
        }

        // Case Management Button Click - Current Page
        private void BtnCaseManagement_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }


        // Create new case button
        private void BtnCreateCase_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var createWindow = new CreateCaseView(_currentLawyer);
                if (createWindow.ShowDialog() == true)
                {
                    // The case was created successfully, refresh list.
                    LoadData();
                    MessageBox.Show("Case created successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open create case window: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // View Details button
        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (CaseDataGrid.SelectedItem is Case selectedCase)
            {
                try
                {
                    var detailsWindow = new CaseDetailsView(selectedCase, _currentLawyer);
                    detailsWindow.ShowDialog();

                    // refresh list
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open case details: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a case first.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        // DataGrid double click event - View details
        private void CaseDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CaseDataGrid.SelectedItem is Case selectedCase)
            {
                try
                {
                    var detailsWindow = new CaseDetailsView(selectedCase, _currentLawyer);
                    detailsWindow.ShowDialog();

                    // refresh list
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open case details: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}