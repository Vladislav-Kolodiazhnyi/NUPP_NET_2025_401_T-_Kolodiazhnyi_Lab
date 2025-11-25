using Microsoft.AspNetCore.Mvc;
using RpgWorld.Infrastructure.Models;
using RpgWorld.Infrastructure.Services;
using RpgWorld.REST.Models;

namespace RpgWorld.REST.Controllers
{
    [ApiController]
    [Route("api/mages")]
    public class MagesController : ControllerBase
    {
        private readonly ICrudServiceAsync<MageModel> _mageService;

        public MagesController(ICrudServiceAsync<MageModel> mageService)
        {
            _mageService = mageService;
        }

        // Мапінг
        private MageDto MapToDto(MageModel model)
        {
            return new MageDto
            {
                Id = model.Id,
                Name = model.Name,
                Level = model.Level,
                Health = model.Health,
                Mana = model.Mana,
                Spell = model.Spell
            };
        }

        private void MapFromDto(MageModel model, MageWriteDto dto)
        {
            model.Name = dto.Name;
            model.Level = dto.Level;
            model.Health = dto.Health;
            model.Mana = dto.Mana;
            model.Spell = dto.Spell;
        }

        // CRUD

        // GET: /api/mages
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MageDto>>> GetAllMages()
        {
            var models = await _mageService.ReadAllAsync();
            return Ok(models.Select(MapToDto));
        }

        // GET: /api/mages/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MageDto>> GetMageById(Guid id)
        {
            var model = await _mageService.ReadAsync(id);
            if (model == null) return NotFound();
            return Ok(MapToDto(model));
        }

        // POST: /api/mages
        [HttpPost]
        public async Task<ActionResult<MageDto>> CreateMage([FromBody] MageWriteDto dto)
        {
            var newModel = new MageModel();
            MapFromDto(newModel, dto);

            await _mageService.CreateAsync(newModel);
            await _mageService.SaveAsync();

            var createdDto = MapToDto(newModel);
            return CreatedAtAction(nameof(GetMageById), new { id = createdDto.Id }, createdDto);
        }

        // PUT: /api/mages/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMage(Guid id, [FromBody] MageWriteDto dto)
        {
            var modelToUpdate = await _mageService.ReadAsync(id);
            if (modelToUpdate == null) return NotFound();

            MapFromDto(modelToUpdate, dto);

            await _mageService.UpdateAsync(modelToUpdate);
            await _mageService.SaveAsync();

            return NoContent();
        }

        // DELETE: /api/mages/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMage(Guid id)
        {
            var modelToDelete = await _mageService.ReadAsync(id);
            if (modelToDelete == null) return NotFound();

            await _mageService.RemoveAsync(modelToDelete);
            await _mageService.SaveAsync();

            return NoContent();
        }
    }
}