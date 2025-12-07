using System.Windows;

namespace OtfhaLoanSystem.Views.LoanOfficer.Dialogs
{
    public partial class NotificationsLogWindow : Window
    {
        public NotificationsLogWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
