using MVVM_FuelTracker.Models;
using System.Collections.ObjectModel;


namespace MVVM_FuelTracker.Services
{
    public class FuelRepository : IFuelRepository
    {
        public ObservableCollection<RefuelRecord> Records { get; } = new();

        public FuelRepository()
        {
            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-20), Mileage = 10000, Liters = 40, PricePerLiter = 55.50 });
            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-10), Mileage = 10400, Liters = 38, PricePerLiter = 56.00 });
            Records.Add(new RefuelRecord { Date = DateTime.Today.AddDays(-3), Mileage = 10750, Liters = 42, PricePerLiter = 55.80 });
        }

        public RefuelRecord? GetById(Guid id) => Records.FirstOrDefault(r => r.Id == id);

        public void Add(RefuelRecord record) => Records.Add(record);

        public void Update(RefuelRecord record)
        {
            var existing = GetById(record.Id) ?? throw new InvalidOperationException("Запись не найдена.");
            existing.CopyFrom(record);
        }

        public void Remove(RefuelRecord record) => Records.Remove(record);
    }
}
