using EquipmentService.Models;

namespace EquipmentService.Repositories
{
    public interface IWarrantyRepository
    {
        Task<IEnumerable<Warranty>> GetAllAsync();
        Task<Warranty> GetByIdAsync(int id);
        Task AddAsync(Warranty warranty);
        Task UpdateAsync(Warranty warranty);
        Task DeleteAsync(int id);
    }
}
