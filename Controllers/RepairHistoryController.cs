using EquipmentService.Models;
using EquipmentService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepairHistoryController : ControllerBase
    {
        private readonly IRepairHistoryRepository _repairHistoryRepository;

        public RepairHistoryController(IRepairHistoryRepository repairHistoryRepository)
        {
            _repairHistoryRepository = repairHistoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var repairHistories = await _repairHistoryRepository.GetAllAsync();
            return Ok(repairHistories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var repairHistory = await _repairHistoryRepository.GetByIdAsync(id);
            if (repairHistory == null)
            {
                return NotFound();
            }
            return Ok(repairHistory);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RepairHistory repairHistory)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _repairHistoryRepository.AddAsync(repairHistory);
            return CreatedAtAction(nameof(GetById), new { id = repairHistory.RepairHistoryId }, repairHistory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, RepairHistory repairHistory)
        {
            if (id != repairHistory.RepairHistoryId)
            {
                return BadRequest();
            }

            await _repairHistoryRepository.UpdateAsync(repairHistory);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repairHistoryRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
