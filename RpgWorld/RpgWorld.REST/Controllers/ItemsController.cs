using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RpgWorld.Infrastructure.Models;
using RpgWorld.Infrastructure.Services;
using RpgWorld.REST.Models;

namespace RpgWorld.REST.Controllers
{
    [ApiController]
    [Route("api/items")]
    [Authorize] // За замовчуванням всі методи потребують авторизації, якщо не вказано інше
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
        // Дозволяємо перегляд всім (навіть гостям)
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetAllItems()
        {
            var models = await _itemService.ReadAllAsync();
            return Ok(models.Select(MapToDto));
        }

        // GET: /api/items/{id}
        // Дозволяємо перегляд конкретного предмета всім
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ItemDto>> GetItemById(Guid id)
        {
            var model = await _itemService.ReadAsync(id);
            if (model == null) return NotFound();
            return Ok(MapToDto(model));
        }

        // POST: /api/items
        // Створювати предмети можуть Адміни та звичайні Юзери
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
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
        // Редагувати можуть Адміни та звичайні Юзери
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User,Moderator")]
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
        // Видаляти може Адмін та Модератор
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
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