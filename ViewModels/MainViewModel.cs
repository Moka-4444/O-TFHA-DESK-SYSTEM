using CommunityToolkit.Mvvm.ComponentModel;

namespace OtfhaLoanSystem.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentViewModel;

        public MainViewModel(LoginViewModel loginViewModel)
        {
            // Start with Login View
            CurrentViewModel = loginViewModel;
        }
    }
}
