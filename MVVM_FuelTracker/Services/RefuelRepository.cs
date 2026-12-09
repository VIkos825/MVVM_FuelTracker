
using Microsoft.EntityFrameworkCore;
using MVVM_FuelTracker.Data;
using MVVM_FuelTracker.Models;

namespace MVVM_FuelTracker.Services
{
    public class RefuelRepository : IRefuelRepository
    {
        private readonly AppDbContext _context;

        public RefuelRepository(AppDbContext context) => _context = context;

        public async Task<List<RefuelRecord>> GetAllAsync()
            => await _context.RefuelRecords
                //.AsNoTracking()
                .OrderBy(r => r.Date)
                .ToListAsync();

        public async Task<RefuelRecord?> GetByIdAsync(int id)
            => await _context.RefuelRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

        public async Task AddAsync(RefuelRecord record)
        {
            _context.RefuelRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RefuelRecord record)
        {
            var existing = await _context.RefuelRecords.FindAsync(record.Id);
            if (existing != null)
            {
                existing.Date = record.Date;
                existing.Mileage = record.Mileage;
                existing.Liters = record.Liters;
                existing.PricePerLiter = record.PricePerLiter;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.RefuelRecords.FindAsync(id);
            if (record != null)
            {
                _context.RefuelRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}
