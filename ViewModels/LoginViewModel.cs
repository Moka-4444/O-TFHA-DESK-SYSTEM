using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OtfhaLoanSystem.Services.Interfaces;
using OtfhaLoanSystem.Stores;
using OtfhaLoanSystem.ViewModels.Admin;

namespace OtfhaLoanSystem.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly IAuthenticationService _authService;
        private readonly INavigationService _navigationService;
        private readonly UserStore _userStore;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _email = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
        private bool _isBusy;

        public LoginViewModel(IAuthenticationService authService, INavigationService navigationService, UserStore userStore)
        {
            _authService = authService;
            _navigationService = navigationService;
            _userStore = userStore;
        }

        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task Login()
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var user = await _authService.Login(Email, Password);
                if (user != null)
                {
                    _userStore.CurrentUser = user;
                    // Navigate to Dashboard
                    _navigationService.NavigateTo<AdminDashboardViewModel>();
                }
                else
                {
                    ErrorMessage = "Invalid email or password";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanLogin()
        {
            return !IsBusy && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
        }
    }
}
