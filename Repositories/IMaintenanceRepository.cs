using EquipmentService.Models;

namespace EquipmentService.Repositories
{
    public interface IMaintenanceRepository
    {
        Task<IEnumerable<Maintenance>> GetAllAsync();
        Task<Maintenance> GetByIdAsync(int id);
        Task AddAsync(Maintenance maintenance);
        Task UpdateAsync(Maintenance maintenance);
        Task DeleteAsync(int id);
    }
}
