using CommunityToolkit.Mvvm.Input;
using MVVM_FuelTracker.Models;
using MVVM_FuelTracker.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class RecordListViewModel : ViewModelBase
    {
        private readonly IFuelRepository _repository;
        private readonly INavigatoinService _navigation;
        private readonly IDialogService _dialogs;

        public override string Title => "Список заправок";

        public ObservableCollection<RefuelRecord> Records => _repository.Records;

        public double TotalExpense => Records.Sum(r => r.RefuelCost);
        public double TotalLiters => Records.Sum(r => r.Liters);
        public bool IsEmpty => Records.Count == 0;

        public double AverageConsumption
        {
            get
            {
                var sorted = Records.OrderBy(r => r.Mileage).ToList();
                if (sorted.Count < 2) return 0;
                var distance = sorted.Last().Mileage - sorted.First().Mileage;
                var fuelUsed = sorted.Skip(1).Sum(r => r.Liters);
                return distance > 0 ? fuelUsed / distance * 100 : 0;
            }
        }

        public RecordListViewModel(IFuelRepository repository, INavigatoinService navigation, IDialogService dialogs)
        {
            _repository = repository;
            _navigation = navigation;
            _dialogs = dialogs;

            Records.CollectionChanged += OnCollectionChanged;
            foreach (var record in Records)
                record.PropertyChanged += OnItemChanged;
        }

        private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems is not null)
                foreach (RefuelRecord r in e.OldItems) r.PropertyChanged -= OnItemChanged;
            if (e.NewItems is not null)
                foreach (RefuelRecord r in e.NewItems) r.PropertyChanged += OnItemChanged;
            Refresh();
        }

        private void OnItemChanged(object? sender, PropertyChangedEventArgs e) => Refresh();

        private void Refresh()
        {
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(TotalLiters));
            OnPropertyChanged(nameof(AverageConsumption));
            OnPropertyChanged(nameof(IsEmpty));
        }

        [RelayCommand]
        private void Add() => _navigation.NavigateTo<RecordAddViewModel>();

        [RelayCommand]
        private void Edit(RefuelRecord? record)
        {
            if (record is null) return;
            _navigation.NavigateTo<RecordEditViewModel>(vm => vm.Load(record.Id));
        }

        [RelayCommand]
        private void Delete(RefuelRecord? record)
        {
            if (record is null) return;
            if (!_dialogs.Confirm($"Удалить заправку от {record.Date:dd.MM.yyyy}?", "Удаление записи")) return;
            _repository.Remove(record);
        }
    }
}
