using MVVM_FuelTracker.Models;
using System.Collections.ObjectModel;

namespace MVVM_FuelTracker.Services
{
    public interface IFuelRepository
    {
        ObservableCollection<RefuelRecord> Records { get; }
        RefuelRecord? GetById(Guid id);
        void Add(RefuelRecord record);
        void Update(RefuelRecord record);
        void Remove(RefuelRecord record);
    }
}
