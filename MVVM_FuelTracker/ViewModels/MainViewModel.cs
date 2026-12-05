using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using System.Collections.ObjectModel;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        public INavigatoinService Navigation { get; }

        public override string Title => "Учет расхода топлива";

        public MainViewModel(INavigatoinService navigation)
        {
            Navigation = navigation;
            Navigation.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(INavigatoinService.CanGoBack))
                    GoBackCommand.NotifyCanExecuteChanged();
            };
            Navigation.NavigateTo<RecordListViewModel>();
        }

        [RelayCommand]
        private void ShowList() => Navigation.NavigateTo<RecordListViewModel>();

        [RelayCommand]
        private void ShowAdd() => Navigation.NavigateTo<RecordAddViewModel>();

        private bool CanGoBack => Navigation.CanGoBack;

        [RelayCommand(CanExecute = nameof(CanGoBack))]
        private void GoBack() => Navigation.GoBack();
    }
}
