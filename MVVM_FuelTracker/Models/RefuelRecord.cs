using CommunityToolkit.Mvvm.ComponentModel;

namespace MVVM_FuelTracker.Models
{
    public partial class RefuelRecord : ObservableObject
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        [ObservableProperty]
        private DateTime date = DateTime.Today;

        [ObservableProperty]
        private double mileage;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(RefuelCost))]
        private double liters;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(RefuelCost))]
        private double pricePerLiter;
        public double RefuelCost => Liters * PricePerLiter;

        public void CopyFrom(RefuelRecord other)
        {
            Date = other.Date;
            Mileage = other.Mileage;
            Liters = other.Liters;
            PricePerLiter = other.PricePerLiter;
        }
    }
}
