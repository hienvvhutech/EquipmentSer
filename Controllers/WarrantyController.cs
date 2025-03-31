using EquipmentService.Models;
using EquipmentService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarrantyController : ControllerBase
    {
        private readonly IWarrantyRepository _warrantyRepository;

        public WarrantyController(IWarrantyRepository warrantyRepository)
        {
            _warrantyRepository = warrantyRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var warranties = await _warrantyRepository.GetAllAsync();
            return Ok(warranties);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var warranty = await _warrantyRepository.GetByIdAsync(id);
            if (warranty == null)
            {
                return NotFound();
            }
            return Ok(warranty);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Warranty warranty)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _warrantyRepository.AddAsync(warranty);
            return CreatedAtAction(nameof(GetById), new { id = warranty.WarrantyId }, warranty);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Warranty warranty)
        {
            if (id != warranty.WarrantyId)
            {
                return BadRequest();
            }

            await _warrantyRepository.UpdateAsync(warranty);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _warrantyRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
