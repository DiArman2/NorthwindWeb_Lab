using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Helpers;
using NorthwindWeb.Models;

namespace NorthwindWeb.Controllers
{
    public class UsStatesController : Controller
    {
        private readonly NorthwindContext _context;

        public UsStatesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: UsStates (paginado de 5 en 5)
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var query = _context.UsStates.AsNoTracking()
                .OrderBy(s => s.StateName);
            await LoadIndicatorsAsync();
            return View(await PaginatedList<UsState>.CreateAsync(query, pageNumber));
        }

        // Indicadores del módulo (calculados en la base de datos)
        private async Task LoadIndicatorsAsync()
        {
            ViewBag.TotalRegistros = await _context.UsStates.CountAsync();

            var porRegion = await _context.UsStates
                .Where(s => s.StateRegion != null)
                .GroupBy(s => s.StateRegion!)
                .Select(g => new { Nombre = g.Key, Total = g.Count() })
                .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
                .ToListAsync();
            ViewBag.TotalRegiones = porRegion.Count;
            ViewBag.RegionTop = porRegion.FirstOrDefault()?.Nombre ?? "—";
            ViewBag.RegionTopTotal = porRegion.FirstOrDefault()?.Total ?? 0;
        }

        // GET: UsStates/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usState = await _context.UsStates
                .FirstOrDefaultAsync(m => m.StateId == id);
            if (usState == null)
            {
                return NotFound();
            }

            return View(usState);
        }

        // GET: UsStates/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UsStates/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StateId,StateName,StateAbbr,StateRegion")] UsState usState)
        {
            if (ModelState.IsValid)
            {
                _context.Add(usState);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(usState);
        }

        // GET: UsStates/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usState = await _context.UsStates.FindAsync(id);
            if (usState == null)
            {
                return NotFound();
            }
            return View(usState);
        }

        // POST: UsStates/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("StateId,StateName,StateAbbr,StateRegion")] UsState usState)
        {
            if (id != usState.StateId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usState);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsStateExists(usState.StateId))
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
            return View(usState);
        }

        // GET: UsStates/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usState = await _context.UsStates
                .FirstOrDefaultAsync(m => m.StateId == id);
            if (usState == null)
            {
                return NotFound();
            }

            return View(usState);
        }

        // POST: UsStates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var usState = await _context.UsStates.FindAsync(id);
            if (usState != null)
            {
                _context.UsStates.Remove(usState);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Estado eliminado correctamente.";
                }
                catch (DbUpdateException ex)
                {
                    // Respaldo: la base rechazó el borrado por una clave foránea
                    TempData["Error"] = DbErrors.ToSpanish(ex, deleting: true);
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UsStateExists(short id)
        {
            return _context.UsStates.Any(e => e.StateId == id);
        }
    }
}
