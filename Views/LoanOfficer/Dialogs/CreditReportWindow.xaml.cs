using System.Windows;

namespace OtfhaLoanSystem.Views.LoanOfficer.Dialogs
{
    public partial class CreditReportWindow : Window
    {
        public CreditReportWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
