using MVVM_FuelTracker.Models;

namespace MVVM_FuelTracker.Services
{
    public interface IRefuelRepository
    {
        Task<List<RefuelRecord>> GetAllAsync();
        Task<RefuelRecord?> GetByIdAsync(int id);
        Task AddAsync(RefuelRecord record);
        Task UpdateAsync(RefuelRecord record);
        Task DeleteAsync(int id);
    }
}
