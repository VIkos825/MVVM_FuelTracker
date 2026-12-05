using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_FuelTracker.Models;
using System.Collections.ObjectModel;

namespace MVVM_FuelTracker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<RefuelRecord> Records { get; } = new();

        [ObservableProperty]
        private DateTime newDate = DateTime.Today;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddRecordCommand))] 
        private double newMileage;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddRecordCommand))] 
        private double newLiters;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddRecordCommand))] 
        private double newPricePerLiter;

        public double TotalExpense => Records.Sum(r => r.RefuelCost);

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

        public MainViewModel()
        {
            Records.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(TotalExpense));
                OnPropertyChanged(nameof(AverageConsumption));
            };

            foreach (var r in Records)
                r.PropertyChanged += (_, e) => OnRecordChanged(e.PropertyName);

            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-20), Mileage = 10000, Liters = 40, PricePerLiter = 55.50 });
            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-10), Mileage = 10400, Liters = 38, PricePerLiter = 56.00 });
            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-3), Mileage = 10750, Liters = 42, PricePerLiter = 55.80 });

            foreach (var r in Records)
                r.PropertyChanged += (_, e) => OnRecordChanged(e.PropertyName);
        }

        private void OnRecordChanged(string? propertyName)
        {
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(AverageConsumption));
        }

        private bool CanAddRecord => NewLiters > 0 && NewPricePerLiter > 0 && NewMileage >= 0;

        [RelayCommand(CanExecute = nameof(CanAddRecord))]
        private void AddRecord()
        {
            var record = new RefuelRecord
            {
                Date = NewDate,
                Mileage = NewMileage,
                Liters = NewLiters,
                PricePerLiter = NewPricePerLiter
            };
            record.PropertyChanged += (_, e) => OnRecordChanged(e.PropertyName);
            Records.Add(record);
            ResetForm();
        }

        [RelayCommand]
        private void RemoveRecord(RefuelRecord? record)
        {
            if (record is null) return;
            record.PropertyChanged -= (_, e) => OnRecordChanged(e.PropertyName);
            Records.Remove(record);
        }

        [RelayCommand]
        private void ResetForm()
        {
            NewDate = DateTime.Today;
            NewMileage = 0;
            NewLiters = 0;
            NewPricePerLiter = 0;
        }
    }
}
