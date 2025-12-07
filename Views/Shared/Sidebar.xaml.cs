using System.Windows;
using System.Windows.Controls;

namespace OtfhaLoanSystem.Views.Shared
{
    public partial class Sidebar : UserControl
    {
        // Public Frame reference to be assigned from parent container (e.g., AdminDashboard)
        public Frame? MainFrame { get; set; }

        public Sidebar()
        {
            InitializeComponent();
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame?.Navigate(new Views.Admin.DashboardHome());
        }

        private void NewLoanApplication_Click(object sender, RoutedEventArgs e)
        {
            MainFrame?.Navigate(new Views.LoanOfficer.NewLoanApplication());
        }

        private void ActiveLoans_Click(object sender, RoutedEventArgs e)
        {
            MainFrame?.Navigate(new Views.LoanOfficer.ActiveLoans());
        }

        // Placeholders for other pages
        private void FarmerProfiles_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.FarmerProfileView());
        }
        private void CreditScore_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.CreditScoreAIView());
        }
        private void Analytics_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.AnalyticsRiskView());
        }
        private void Payments_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.PaymentsView());
        }
        private void Notifications_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.NotificationsView());
        }
        private void Users_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.UsersRolesView());
        }
        private void SystemLogs_Click(object sender, RoutedEventArgs e) 
        { 
            MainFrame?.Navigate(new Views.LoanOfficer.SystemLogsView());
        }
        private void Settings_Click(object sender, RoutedEventArgs e) { /* Navigate to Settings */ }
    }
}
