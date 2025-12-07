using OtfhaLoanSystem.ViewModels;

namespace OtfhaLoanSystem.Services.Interfaces
{
    public interface INavigationService
    {
        void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;
        void NavigateTo<TViewModel>(object parameter) where TViewModel : ViewModelBase;
    }
}
