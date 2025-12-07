using System.Windows;

namespace OtfhaLoanSystem.Views.LoanOfficer.Dialogs
{
    public partial class CreditHistoryWindow : Window
    {
        public CreditHistoryWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
