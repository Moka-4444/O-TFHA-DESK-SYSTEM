namespace OtfhaLoanSystem.Services.Interfaces
{
    public interface IDialogService
    {
        void ShowAlert(string message);
        void ShowMessage(string title, string message);
    }
}
