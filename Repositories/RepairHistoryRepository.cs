using EquipmentSer.Models;
using EquipmentService.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentService.Repositories
{
    public class RepairHistoryRepository : IRepairHistoryRepository
    {
        private readonly ApplicationDbContext _context;

        public RepairHistoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RepairHistory>> GetAllAsync()
        {
            return await _context.RepairHistories.ToListAsync();
        }

        public async Task<RepairHistory> GetByIdAsync(int id)
        {
            return await _context.RepairHistories.FindAsync(id);
        }

        public async Task AddAsync(RepairHistory repairHistory)
        {
            await _context.RepairHistories.AddAsync(repairHistory);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RepairHistory repairHistory)
        {
            _context.RepairHistories.Attach(repairHistory);
            _context.Entry(repairHistory).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var repairHistory = await _context.RepairHistories.FindAsync(id);
            if (repairHistory != null)
            {
                _context.RepairHistories.Remove(repairHistory);
                await _context.SaveChangesAsync();
            }
        }
    }
}
