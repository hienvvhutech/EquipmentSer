using EquipmentSer.Models;
using EquipmentService.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentService.Repositories
{
    public class WarrantyRepository : IWarrantyRepository
    {
        private readonly ApplicationDbContext _context;

        public WarrantyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Warranty>> GetAllAsync()
        {
            return await _context.Warranties.ToListAsync();
        }

        public async Task<Warranty> GetByIdAsync(int id)
        {
            return await _context.Warranties.FindAsync(id);
        }

        public async Task AddAsync(Warranty warranty)
        {
            await _context.Warranties.AddAsync(warranty);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Warranty warranty)
        {
            _context.Warranties.Attach(warranty);
            _context.Entry(warranty).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var warranty = await _context.Warranties.FindAsync(id);
            if (warranty != null)
            {
                _context.Warranties.Remove(warranty);
                await _context.SaveChangesAsync();
            }
        }
    }
}
