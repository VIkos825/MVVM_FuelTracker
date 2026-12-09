using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using MVVM_FuelTracker.ViewModels;
using System.Windows.Navigation;

namespace MVVM_FuelTracker.Services
{
    public partial class NavigationService : ObservableObject, INavigatoinService
    {
        private readonly IServiceProvider _provider;
        private readonly Stack<ViewModelBase> _history = new();

        [ObservableProperty]
        private ViewModelBase? currentViewModel;

        [ObservableProperty]
        private bool canGoBack;

        public NavigationService(IServiceProvider provider) => _provider = provider;

        public void NavigateTo<TViewModel>(Action<TViewModel>? configure = null) where TViewModel : ViewModelBase
        {
            if (CurrentViewModel is TViewModel) return;
            if (CurrentViewModel is not null)
                _history.Push(CurrentViewModel);

            var viewModel = _provider.GetRequiredService<TViewModel>();
            configure?.Invoke(viewModel);
            CurrentViewModel = viewModel;
            CanGoBack = _history.Count > 0;
        }

        public void GoBack()
        {
            if (!CanGoBack) return;
            CurrentViewModel = _history.Pop();
            CanGoBack = _history.Count > 0;
        }
    }
}
