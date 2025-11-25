using Microsoft.AspNetCore.Mvc;
using RpgWorld.Infrastructure.Models;
using RpgWorld.Infrastructure.Services;
using RpgWorld.REST.Models;

namespace RpgWorld.REST.Controllers
{
    [ApiController]
    [Route("api/warriors")]
    public class WarriorsController : ControllerBase
    {
        private readonly ICrudServiceAsync<WarriorModel> _warriorService;

        // Отримуємо сервіс через DI
        public WarriorsController(ICrudServiceAsync<WarriorModel> warriorService)
        {
            _warriorService = warriorService;
        }

        // Методи для мапінгу

        private WarriorDto MapToDto(WarriorModel model)
        {
            return new WarriorDto
            {
                Id = model.Id,
                Name = model.Name,
                Level = model.Level,
                Health = model.Health,
                Strength = model.Strength,
                WeaponType = model.WeaponType
            };
        }

        private void MapFromDto(WarriorModel model, WarriorWriteDto dto)
        {
            // Оновлюємо властивості існуючої моделі
            model.Name = dto.Name;
            model.Level = dto.Level;
            model.Health = dto.Health;
            model.Strength = dto.Strength;
            model.WeaponType = dto.WeaponType;
        }

        // CRUD Операції 

        // GET: /api/warriors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarriorDto>>> GetAllWarriors()
        {
            var models = await _warriorService.ReadAllAsync();
            var dtos = models.Select(MapToDto);
            return Ok(dtos); // HTTP 200 OK
        }

        // GET: /api/warriors/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<WarriorDto>> GetWarriorById(Guid id)
        {
            var model = await _warriorService.ReadAsync(id);

            if (model == null)
            {
                return NotFound($"Warrior with Id {id} not found."); // HTTP 404
            }

            return Ok(MapToDto(model)); // HTTP 200 OK
        }

        // POST: /api/warriors
        [HttpPost]
        public async Task<ActionResult<WarriorDto>> CreateWarrior([FromBody] WarriorWriteDto dto)
        {
            var newModel = new WarriorModel();
            MapFromDto(newModel, dto);

            await _warriorService.CreateAsync(newModel);
            await _warriorService.SaveAsync();

            var createdDto = MapToDto(newModel);

            // HTTP 201 Created
            return CreatedAtAction(nameof(GetWarriorById), new { id = createdDto.Id }, createdDto);
        }

        // PUT: /api/warriors/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWarrior(Guid id, [FromBody] WarriorWriteDto dto)
        {
            var modelToUpdate = await _warriorService.ReadAsync(id);

            if (modelToUpdate == null)
            {
                return NotFound($"Warrior with Id {id} not found."); // HTTP 404
            }

            MapFromDto(modelToUpdate, dto);

            await _warriorService.UpdateAsync(modelToUpdate);
            await _warriorService.SaveAsync();

            return NoContent(); // 204 No Content
        }

        // DELETE: /api/warriors/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarrior(Guid id)
        {
            var modelToDelete = await _warriorService.ReadAsync(id);

            if (modelToDelete == null)
            {
                return NotFound($"Warrior with Id {id} not found."); // HTTP 404
            }

            await _warriorService.RemoveAsync(modelToDelete);
            await _warriorService.SaveAsync();

            return NoContent(); // HTTP 204 No Content
        }
    }
}