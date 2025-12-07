using System.Windows;

namespace OtfhaLoanSystem.Views.LoanOfficer.Dialogs
{
    public partial class PaymentHistoryWindow : Window
    {
        public PaymentHistoryWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
