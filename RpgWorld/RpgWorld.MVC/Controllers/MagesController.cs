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
    public class MagesController : Controller
    {
        private readonly RpgWorldContext _context;

        public MagesController(RpgWorldContext context)
        {
            _context = context;
        }

        // GET: Mages
        public async Task<IActionResult> Index()
        {
            return View(await _context.Mages.ToListAsync());
        }

        // GET: Mages/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mageModel = await _context.Mages
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mageModel == null)
            {
                return NotFound();
            }

            return View(mageModel);
        }

        // GET: Mages/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Mana,Spell,Id,Name,Level,Health")] MageModel mageModel)
        {
            if (ModelState.IsValid)
            {
                mageModel.Id = Guid.NewGuid();
                _context.Add(mageModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mageModel);
        }

        // GET: Mages/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mageModel = await _context.Mages.FindAsync(id);
            if (mageModel == null)
            {
                return NotFound();
            }
            return View(mageModel);
        }

        // POST: Mages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Mana,Spell,Id,Name,Level,Health")] MageModel mageModel)
        {
            if (id != mageModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mageModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MageModelExists(mageModel.Id))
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
            return View(mageModel);
        }

        // GET: Mages/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mageModel = await _context.Mages
                .FirstOrDefaultAsync(m => m.Id == id);
            if (mageModel == null)
            {
                return NotFound();
            }

            return View(mageModel);
        }

        // POST: Mages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var mageModel = await _context.Mages.FindAsync(id);
            if (mageModel != null)
            {
                _context.Mages.Remove(mageModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MageModelExists(Guid id)
        {
            return _context.Mages.Any(e => e.Id == id);
        }
    }
}
