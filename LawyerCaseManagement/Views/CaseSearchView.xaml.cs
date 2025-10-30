using LawyerCaseManagement.Data;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using LawyerCaseManagement.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LawyerCaseManagement
{

    public partial class CaseSearchView : Window
    {
        private readonly Lawyer _currentLawyer;
        private readonly ICaseService _caseService;
        private List<Case> _allCases;
        private List<Case> _myCases;
        private List<Lawyer> _allLawyers;
        private bool _isLoaded = false;  

        public CaseSearchView(Lawyer loggedInLawyer)
        {
            InitializeComponent();

            _currentLawyer = loggedInLawyer;
            _caseService = new CaseService(FileStorageHelper.CasesFile);

            
            _allCases = new List<Case>();
            _myCases = new List<Case>();
            _allLawyers = new List<Lawyer>();

            // Using the Loaded event to delay loading data
            this.Loaded += CaseSearchView_Loaded;
        }

        //Executed after the window is loaded
        private void CaseSearchView_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                _allLawyers = LoadLawyers(FileStorageHelper.LawyersFile);
                _allCases = _caseService.GetCases() ?? new List<Case>();
                _myCases = _allCases
                    .Where(c => c.LawyerId == _currentLawyer.LawyerId.ToString())
                    .ToList();

                _isLoaded = true;  
                DisplayCases(_allCases);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// Load Lawyer Data
        private List<Lawyer> LoadLawyers(string path)
        {
            var list = new List<Lawyer>();

            if (!File.Exists(path))
            {
                return list;
            }

            try
            {
                foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',');

                    if (parts.Length >= 4)
                    {
                        list.Add(new Lawyer
                        {
                            LawyerId = int.Parse(parts[0]),
                            Name = parts[1].Trim(),
                            Username = parts[2].Trim(),
                            Password = parts[3].Trim()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load lawyers: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return list;
        }


        // Show Cases list
        private void DisplayCases(List<Case> cases)
        {
            
            if (CaseDataGrid == null)
            {
                return;
            }

            if (cases == null)
            {
                cases = new List<Case>();
            }

            // Fill in lawyer's name
            foreach (var c in cases)
            {
                if (string.IsNullOrWhiteSpace(c.LawyerName) && _allLawyers != null)
                {
                    var lawyer = _allLawyers.FirstOrDefault(l => l.LawyerId.ToString() == c.LawyerId);
                    c.LawyerName = lawyer?.Name ?? "Unknown";
                }
            }

            CaseDataGrid.ItemsSource = cases;
        }


        // Case Search Button Click
        private void CaseSearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;
            RefreshData();
        }

        
        /// Case Management Button Click
        private void CaseManagementButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var myCasesWindow = new MyCasesView(_currentLawyer);
                myCasesWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Case Management: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        // ComboBox selection
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // multiple check
            if (!_isLoaded || SearchBox == null || CaseDataGrid == null) return;

            SearchBox.Text = "";

            var combo = sender as ComboBox;
            string selected = (combo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All Cases";

            if (selected == "My Cases")
            {
                DisplayCases(_myCases);
            }
            else
            {
                DisplayCases(_allCases);
            }
        }


        // Search Button Click
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;
            ApplyFilters();
        }

        // Apply filter
        private void ApplyFilters()
        {

            if (!_isLoaded || MyComboBox == null || MyComboBox.SelectedItem == null)
            {
                return;
            }

            var baseList = ((ComboBoxItem)MyComboBox.SelectedItem).Content.ToString() == "My Cases"
                ? _myCases : _allCases;

            var keyword = SearchBox?.Text?.Trim().ToLower() ?? "";
            var filteredList = baseList;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filteredList = filteredList
                    .Where(c => c.Title.ToLower().Contains(keyword) ||
                                c.CaseNumber.ToLower().Contains(keyword) ||
                                (c.Description ?? "").ToLower().Contains(keyword) ||
                                (c.LawyerName ?? "").ToLower().Contains(keyword))
                    .ToList();
            }

            DisplayCases(filteredList);
        }


        /// View Details Button
        private void BtnViewDetails_Click(object sender, RoutedEventArgs e)
        {
            if (CaseDataGrid == null || CaseDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Please select a case first.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CaseDataGrid.SelectedItem is Case selectedCase)
            {
                try
                {
                    var detailsWindow = new CaseDetailsView(selectedCase, _currentLawyer);
                    detailsWindow.ShowDialog();
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open case details: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        // Double-click to view details
        private void CaseDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (CaseDataGrid == null || CaseDataGrid.SelectedItem == null)
            {
                return;
            }

            if (CaseDataGrid.SelectedItem is Case selectedCase)
            {
                try
                {
                    var detailsWindow = new CaseDetailsView(selectedCase, _currentLawyer);
                    detailsWindow.ShowDialog();
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open case details: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// Refresh Data
        private void RefreshData()
        {
            try
            {
                _allCases = _caseService.GetCases() ?? new List<Case>();
                _myCases = _allCases
                    .Where(c => c.LawyerId == _currentLawyer.LawyerId.ToString())
                    .ToList();

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to refresh data: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// Use GroupBy and Lambda to get case statistics
        public Dictionary<string, int> GetCaseStatistics()
        {
            return _caseService.GetCases()
                .GroupBy(c => c.Status)
                .ToDictionary(g => g.Key, g => g.Count());
        }

    }
}