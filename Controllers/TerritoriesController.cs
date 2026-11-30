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
    public class TerritoriesController : Controller
    {
        private readonly NorthwindContext _context;

        public TerritoriesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Territories (paginado de 5 en 5)
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var query = _context.Territories.AsNoTracking()
                .Include(t => t.Region)
                .OrderBy(t => t.TerritoryId);
            await LoadIndicatorsAsync();
            return View(await PaginatedList<Territory>.CreateAsync(query, pageNumber));
        }

        // Indicadores del módulo (calculados en la base de datos)
        private async Task LoadIndicatorsAsync()
        {
            ViewBag.TotalRegistros = await _context.Territories.CountAsync();
            ViewBag.ConEmpleados = await _context.Territories.CountAsync(t => t.Employees.Any());
            ViewBag.SinEmpleados = await _context.Territories.CountAsync(t => !t.Employees.Any());
        }

        // GET: Territories/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var territory = await _context.Territories
                .Include(t => t.Region)
                .FirstOrDefaultAsync(m => m.TerritoryId == id);
            if (territory == null)
            {
                return NotFound();
            }

            return View(territory);
        }

        // GET: Territories/Create
        public IActionResult Create()
        {
            ViewData["RegionId"] = new SelectList(_context.Regions.OrderBy(r => r.RegionDescription), "RegionId", "RegionDescription");
            return View();
        }

        // POST: Territories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
        {
            // El código lo escribe el usuario: validar que no exista
            territory.TerritoryId = territory.TerritoryId?.Trim()!;
            if (!string.IsNullOrEmpty(territory.TerritoryId)
                && await _context.Territories.AnyAsync(t => t.TerritoryId == territory.TerritoryId))
            {
                ModelState.AddModelError(nameof(Territory.TerritoryId),
                    $"Ya existe un territorio con el código {territory.TerritoryId}.");
            }

            // La región elegida debe existir (clave foránea)
            if (!await _context.Regions.AnyAsync(r => r.RegionId == territory.RegionId))
            {
                ModelState.AddModelError(nameof(Territory.RegionId), "La región seleccionada no existe.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(territory);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Territorio creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    // Respaldo si otro usuario creó el mismo código entre la validación y el guardado
                    _context.Entry(territory).State = EntityState.Detached;
                    ModelState.AddModelError("", DbErrors.ToSpanish(ex));
                }
            }
            ViewData["RegionId"] = new SelectList(_context.Regions.OrderBy(r => r.RegionDescription), "RegionId", "RegionDescription", territory.RegionId);
            return View(territory);
        }

        // GET: Territories/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var territory = await _context.Territories.FindAsync(id);
            if (territory == null)
            {
                return NotFound();
            }
            ViewData["RegionId"] = new SelectList(_context.Regions.OrderBy(r => r.RegionDescription), "RegionId", "RegionDescription", territory.RegionId);
            return View(territory);
        }

        // POST: Territories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
        {
            if (id != territory.TerritoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(territory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerritoryExists(territory.TerritoryId))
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
            ViewData["RegionId"] = new SelectList(_context.Regions.OrderBy(r => r.RegionDescription), "RegionId", "RegionDescription", territory.RegionId);
            return View(territory);
        }

        // GET: Territories/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var territory = await _context.Territories
                .Include(t => t.Region)
                .FirstOrDefaultAsync(m => m.TerritoryId == id);
            if (territory == null)
            {
                return NotFound();
            }

            ViewBag.BloqueoEliminar = await GetDeleteBlockAsync(id);

            return View(territory);
        }

        // POST: Territories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            // Comprobar dependientes antes de borrar; la vista Delete muestra el motivo
            if (await GetDeleteBlockAsync(id) != null)
            {
                return RedirectToAction(nameof(Delete), new { id });
            }

            var territory = await _context.Territories.FindAsync(id);
            if (territory != null)
            {
                _context.Territories.Remove(territory);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Territorio eliminado correctamente.";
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

        // Motivo por el que no se puede eliminar, o null si no tiene dependientes
        private async Task<string?> GetDeleteBlockAsync(string id)
        {
            return DbErrors.DependentsMessage("el territorio",
                (await _context.Employees.CountAsync(e => e.Territories.Any(t => t.TerritoryId == id)), "empleado asignado", "empleados asignados"));
        }

        private bool TerritoryExists(string id)
        {
            return _context.Territories.Any(e => e.TerritoryId == id);
        }
    }
}
