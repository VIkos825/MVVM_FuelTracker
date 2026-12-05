using MVVM_FuelTracker.ViewModels;
using System.ComponentModel;

namespace MVVM_FuelTracker.Services
{
    public interface INavigatoinService : INotifyPropertyChanged
    {
        ViewModelBase? CurrentViewModel { get; }
        bool CanGoBack { get; }
        void NavigateTo<TViewModel>(Action<TViewModel>? configure = null) where TViewModel : ViewModelBase;
        void GoBack();
    }
}
