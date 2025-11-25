using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RpgWorld.Infrastructure.Data;
using RpgWorld.Infrastructure.Models;

namespace RpgWorld.MVC.Controllers
{
    public class WarriorsController : Controller
    {
        private readonly RpgWorldContext _context;

        public WarriorsController(RpgWorldContext context)
        {
            _context = context;
        }

        // GET: Warriors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Warriors.ToListAsync());
        }

        // GET: Warriors/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warriorModel = await _context.Warriors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (warriorModel == null)
            {
                return NotFound();
            }

            return View(warriorModel);
        }

        // GET: Warriors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Warriors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Strength,WeaponType,Id,Name,Level,Health")] WarriorModel warriorModel)
        {
            if (ModelState.IsValid)
            {
                warriorModel.Id = Guid.NewGuid();
                _context.Add(warriorModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(warriorModel);
        }

        // GET: Warriors/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warriorModel = await _context.Warriors.FindAsync(id);
            if (warriorModel == null)
            {
                return NotFound();
            }
            return View(warriorModel);
        }

        // POST: Warriors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Strength,WeaponType,Id,Name,Level,Health")] WarriorModel warriorModel)
        {
            if (id != warriorModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(warriorModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WarriorModelExists(warriorModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(warriorModel);
        }

        // GET: Warriors/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warriorModel = await _context.Warriors
                .FirstOrDefaultAsync(m => m.Id == id);
            if (warriorModel == null)
            {
                return NotFound();
            }

            return View(warriorModel);
        }

        // POST: Warriors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var warriorModel = await _context.Warriors.FindAsync(id);
            if (warriorModel != null)
            {
                _context.Warriors.Remove(warriorModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WarriorModelExists(Guid id)
        {
            return _context.Warriors.Any(e => e.Id == id);
        }
    }
}
