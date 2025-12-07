using System;
using Microsoft.Extensions.DependencyInjection;
using OtfhaLoanSystem.Services.Interfaces;
using OtfhaLoanSystem.ViewModels;

namespace OtfhaLoanSystem.Services
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private MainViewModel? _mainViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // We need to set this after MainViewModel is created to avoid circular dependency in DI constructor
        public void SetMainViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
        }

        public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
        {
            if (_mainViewModel == null) return;

            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
            _mainViewModel.CurrentViewModel = viewModel;
        }

        public void NavigateTo<TViewModel>(object parameter) where TViewModel : ViewModelBase
        {
            if (_mainViewModel == null) return;

            var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
            // If TViewModel has a method to accept parameter, call it here.
            // For Phase 1, we just navigate.
            _mainViewModel.CurrentViewModel = viewModel;
        }
    }
}
