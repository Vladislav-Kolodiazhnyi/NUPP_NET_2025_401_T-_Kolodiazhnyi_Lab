using Microsoft.AspNetCore.Mvc;
using RpgWorld.Infrastructure.Models;
using RpgWorld.Infrastructure.Services;
using RpgWorld.REST.Models;

namespace RpgWorld.REST.Controllers
{
    [ApiController]
    [Route("api/items")]
    public class ItemsController : ControllerBase
    {
        private readonly ICrudServiceAsync<ItemModel> _itemService;

        public ItemsController(ICrudServiceAsync<ItemModel> itemService)
        {
            _itemService = itemService;
        }

        // Мапінг
        private ItemDto MapToDto(ItemModel model)
        {
            return new ItemDto
            {
                Id = model.Id,
                Name = model.Name,
                Value = model.Value,
                CharacterId = model.CharacterId
            };
        }

        private void MapFromDto(ItemModel model, ItemWriteDto dto)
        {
            model.Name = dto.Name;
            model.Value = dto.Value;
            model.CharacterId = dto.CharacterId;
        }

        // CRUD

        // GET: /api/items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetAllItems()
        {
            var models = await _itemService.ReadAllAsync();
            return Ok(models.Select(MapToDto));
        }

        // GET: /api/items/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetItemById(Guid id)
        {
            var model = await _itemService.ReadAsync(id);
            if (model == null) return NotFound();
            return Ok(MapToDto(model));
        }

        // POST: /api/items
        [HttpPost]
        public async Task<ActionResult<ItemDto>> CreateItem([FromBody] ItemWriteDto dto)
        {
            var newModel = new ItemModel();
            MapFromDto(newModel, dto);

            await _itemService.CreateAsync(newModel);
            await _itemService.SaveAsync();

            var createdDto = MapToDto(newModel);
            return CreatedAtAction(nameof(GetItemById), new { id = createdDto.Id }, createdDto);
        }

        // PUT: /api/items/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(Guid id, [FromBody] ItemWriteDto dto)
        {
            var modelToUpdate = await _itemService.ReadAsync(id);
            if (modelToUpdate == null) return NotFound();

            MapFromDto(modelToUpdate, dto);

            await _itemService.UpdateAsync(modelToUpdate);
            await _itemService.SaveAsync();

            return NoContent();
        }

        // DELETE: /api/items/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            var modelToDelete = await _itemService.ReadAsync(id);
            if (modelToDelete == null) return NotFound();

            await _itemService.RemoveAsync(modelToDelete);
            await _itemService.SaveAsync();

            return NoContent();
        }
    }
}