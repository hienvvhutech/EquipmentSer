using EquipmentService.Models;
using EquipmentService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private readonly IMaintenanceRepository _maintenanceRepository;

        public MaintenanceController(IMaintenanceRepository maintenanceRepository)
        {
            _maintenanceRepository = maintenanceRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var maintenances = await _maintenanceRepository.GetAllAsync();
            return Ok(maintenances);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var maintenance = await _maintenanceRepository.GetByIdAsync(id);
            if (maintenance == null)
            {
                return NotFound();
            }
            return Ok(maintenance);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Maintenance maintenance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _maintenanceRepository.AddAsync(maintenance);
            return CreatedAtAction(nameof(GetById), new { id = maintenance.MaintenanceId }, maintenance);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Maintenance maintenance)
        {
            if (id != maintenance.MaintenanceId)
            {
                return BadRequest();
            }

            await _maintenanceRepository.UpdateAsync(maintenance);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _maintenanceRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
