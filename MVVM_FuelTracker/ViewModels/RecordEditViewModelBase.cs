using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_FuelTracker.ViewModels
{
    public abstract partial class RecordEditViewModelBase : ViewModelBase
    {
        protected readonly IRefuelRepository Repository;
        protected readonly INavigatoinService Navigation;
        protected readonly IDialogService Dialogs;

        [ObservableProperty] private DateTime date = DateTime.Today;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
        private double mileage;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
        [NotifyPropertyChangedFor(nameof(RefuelCost))]
        private double liters;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
        [NotifyPropertyChangedFor(nameof(RefuelCost))]
        private double pricePerLiter;

        public double RefuelCost => Liters * PricePerLiter;

        protected RecordEditViewModelBase(IRefuelRepository repository, INavigatoinService navigation, IDialogService dialogs)
        {
            Repository = repository;
            Navigation = navigation;
            Dialogs = dialogs;
        }

        protected RefuelRecord BuildRecord() => new()
        {
            Date = Date,
            Mileage = Mileage,
            Liters = Liters,
            PricePerLiter = PricePerLiter
        };

        private bool CanSave() => Liters > 0 && PricePerLiter > 0 && Mileage >= 0;

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            try
            {
                await SaveCoreAsync();
                Navigation.GoBack();
            }
            catch (Exception ex)
            {
                Dialogs.ShowError(ex.Message);
            }
        }

        protected abstract Task SaveCoreAsync();

        [RelayCommand]
        private void Back() => Navigation.GoBack();
    }
}
