using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RpgWorld.Infrastructure.Models;

namespace RpgWorld.REST.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // Метод для створення нової ролі
        [HttpPost("create-role")]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            // Перевіряємо, чи така роль вже є
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
                return Ok($"Роль {roleName} успішно створена.");
            }
            return BadRequest("Така роль вже існує.");
        }

        // Метод для призначення ролі користувачу
        [HttpPost("assign-role")]
        public async Task<IActionResult> AssignRole(string email, string roleName)
        {
            // Шукаємо користувача за email
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return NotFound("Користувача не знайдено.");

            // Шукаємо роль
            if (!await _roleManager.RoleExistsAsync(roleName)) return NotFound("Роль не знайдено.");

            // Додаємо роль
            await _userManager.AddToRoleAsync(user, roleName);
            return Ok($"Користувачу {email} додано роль {roleName}.");
        }
    }
}