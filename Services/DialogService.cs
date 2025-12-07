using System.Windows;
using OtfhaLoanSystem.Services.Interfaces;

namespace OtfhaLoanSystem.Services
{
    public class DialogService : IDialogService
    {
        public void ShowAlert(string message)
        {
            MessageBox.Show(message, "Alert", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowMessage(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
