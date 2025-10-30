using LawyerCaseManagement.Data;
using LawyerCaseManagement.Models;
using LawyerCaseManagement.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

// The backend stores the lawyer's account information in advance, so users can log in directly without registering.
// Function: Obtain the user's account and password → Verify → Upon successful verification, proceed to the main page (CaseSearchView) → 验证失败显示错误提示）

namespace LawyerCaseManagement
{

    public partial class LoginWindow : Window
    {
        private readonly IAuthenticationService _authenticationService;

        public LoginWindow()
        {
            InitializeComponent();
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "lawyers.txt");
            _authenticationService = new AuthenticationService(path);
        }

        // Event executed when the Login button is clicked
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Get user input
            string username = AccountTextBox.Text.Trim();
            string password = PasswordBox.Password;

            Lawyer loggedInLawyer = _authenticationService.Authenticate(username, password);

            // Verify account and password
            if (loggedInLawyer != null)
            {
                // Use polymorphic methods - checking for high priority cases
                var caseService = new CaseService(FileStorageHelper.CasesFile);
                var prioritizedCases = caseService.GetPrioritizedCases();
                var highPriorityCases = prioritizedCases.Where(c => c.GetPriority() == 3).Take(5).ToList();

                // Welcome message
                string welcomeMessage = $"Welcome Lawyer {loggedInLawyer.Name} (ID {loggedInLawyer.LawyerId})!";

                // Add reminder if there is a high priority case
                if (highPriorityCases.Any())
                {
                    welcomeMessage += $"\n\n⚠️ Alert: You have {highPriorityCases.Count} high priority case(s) requiring immediate attention!";
                    welcomeMessage += "\n(Criminal cases in progress)";
                }

                // Verification successful - welcome prompt box pops up
                MessageBox.Show(welcomeMessage, "Login Successful",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Open casesearch view
                CaseSearchView mainWindow = new CaseSearchView(loggedInLawyer);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // If verification fails, an error pop-up window will appear
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}