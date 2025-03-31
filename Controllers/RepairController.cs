using EquipmentService.Models;
using EquipmentService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RepairController : ControllerBase
    {
        private readonly IRepairRepository _repairRepository;

        public RepairController(IRepairRepository repairRepository)
        {
            _repairRepository = repairRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var repairs = await _repairRepository.GetAllAsync();
            return Ok(repairs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var repair = await _repairRepository.GetByIdAsync(id);
            if (repair == null)
            {
                return NotFound();
            }
            return Ok(repair);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Repair repair)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _repairRepository.AddAsync(repair);
            return CreatedAtAction(nameof(GetById), new { id = repair.RepairId }, repair);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Repair repair)
        {
            if (id != repair.RepairId)
            {
                return BadRequest();
            }

            await _repairRepository.UpdateAsync(repair);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repairRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
