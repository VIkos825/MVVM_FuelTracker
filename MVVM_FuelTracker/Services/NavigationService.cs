using CommunityToolkit.Mvvm.ComponentModel;
using MVVM_FuelTracker.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MVVM_FuelTracker.Services
{
    public partial class NavigationService : ObservableObject, INavigatoinService
    {
        private readonly IServiceProvider _provider;
        private readonly Stack<ViewModelBase> _history = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanGoBack))]
        private ViewModelBase? currentViewModel;

        public NavigationService(IServiceProvider provider) => _provider = provider;

        public bool CanGoBack => _history.Count > 0;

        public void NavigateTo<TViewModel>(Action<TViewModel>? configure = null) where TViewModel : ViewModelBase
        {
            if (CurrentViewModel is not null)
                _history.Push(CurrentViewModel);

            var viewModel = _provider.GetRequiredService<TViewModel>();
            configure?.Invoke(viewModel);
            CurrentViewModel = viewModel;
        }

        public void GoBack()
        {
            if (!CanGoBack) return;
            CurrentViewModel = _history.Pop();
        }
    }
}
