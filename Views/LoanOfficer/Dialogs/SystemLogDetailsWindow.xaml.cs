using System.Windows;

namespace OtfhaLoanSystem.Views.LoanOfficer.Dialogs
{
    public partial class SystemLogDetailsWindow : Window
    {
        public SystemLogDetailsWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
