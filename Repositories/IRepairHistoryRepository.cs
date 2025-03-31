using EquipmentService.Models;

namespace EquipmentService.Repositories
{
    public interface IRepairHistoryRepository
    {
        Task<IEnumerable<RepairHistory>> GetAllAsync();
        Task<RepairHistory> GetByIdAsync(int id);
        Task AddAsync(RepairHistory repairHistory);
        Task UpdateAsync(RepairHistory repairHistory);
        Task DeleteAsync(int id);
    }
}
