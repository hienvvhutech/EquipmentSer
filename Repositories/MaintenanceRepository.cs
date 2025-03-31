using EquipmentSer.Models;
using EquipmentService.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentService.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Maintenance>> GetAllAsync()
        {
            return await _context.Maintenances.ToListAsync();
        }

        public async Task<Maintenance> GetByIdAsync(int id)
        {
            return await _context.Maintenances.FindAsync(id);
        }

        public async Task AddAsync(Maintenance maintenance)
        {
            await _context.Maintenances.AddAsync(maintenance);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Maintenance maintenance)
        {
            _context.Maintenances.Attach(maintenance);
            _context.Entry(maintenance).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);
            if (maintenance != null)
            {
                _context.Maintenances.Remove(maintenance);
                await _context.SaveChangesAsync();
            }
        }
    }
}
