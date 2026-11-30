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
    public class EmployeesController : Controller
    {
        private readonly NorthwindContext _context;

        public EmployeesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Employees (paginado de 5 en 5)
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var query = _context.Employees.AsNoTracking()
                .Include(e => e.ReportsToNavigation)
                .OrderBy(e => e.LastName).ThenBy(e => e.FirstName);
            await LoadIndicatorsAsync();
            return View(await PaginatedList<Employee>.CreateAsync(query, pageNumber));
        }

        // Indicadores del módulo (calculados en la base de datos)
        private async Task LoadIndicatorsAsync()
        {
            ViewBag.TotalRegistros = await _context.Employees.CountAsync();

            // Agrupación por país: solo viajan a memoria los grupos ya contados
            var porPais = await _context.Employees
                .Where(e => e.Country != null)
                .GroupBy(e => e.Country!)
                .Select(g => new { Nombre = g.Key, Total = g.Count() })
                .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
                .ToListAsync();
            ViewBag.PorPais = porPais.Select(g => new KeyValuePair<string, int>(g.Nombre, g.Total)).ToList();
            ViewBag.PaisTop = porPais.FirstOrDefault()?.Nombre ?? "—";
            ViewBag.PaisTopTotal = porPais.FirstOrDefault()?.Total ?? 0;

            // Ciudad con más empleados
            var ciudadTop = await _context.Employees
                .Where(e => e.City != null)
                .GroupBy(e => e.City!)
                .Select(g => new { Nombre = g.Key, Total = g.Count() })
                .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
                .FirstOrDefaultAsync();
            ViewBag.CiudadTop = ciudadTop?.Nombre ?? "—";
            ViewBag.CiudadTopTotal = ciudadTop?.Total ?? 0;
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Incluye los territorios asignados (employee_territories) con su región
            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .Include(e => e.Territories.OrderBy(t => t.TerritoryDescription))
                    .ThenInclude(t => t.Region)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["ReportsTo"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName");
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ReportsTo"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", employee.ReportsTo);
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Territories)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["ReportsTo"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", employee.ReportsTo);
            await LoadTerritoryOptionsAsync(employee.Territories.Select(t => t.TerritoryId));
            return View(employee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee,
            string[]? selectedTerritories)
        {
            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            var selected = (selectedTerritories ?? []).ToHashSet();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    // La foto no se edita en el formulario: conservar la que ya existe
                    _context.Entry(employee).Property(e => e.Photo).IsModified = false;

                    // employee_territories: cargar las asignaciones actuales y aplicar las casillas
                    await _context.Entry(employee).Collection(e => e.Territories).LoadAsync();
                    foreach (var territory in employee.Territories.Where(t => !selected.Contains(t.TerritoryId)).ToList())
                    {
                        employee.Territories.Remove(territory);
                    }
                    var toAdd = selected.Except(employee.Territories.Select(t => t.TerritoryId)).ToList();
                    foreach (var territory in await _context.Territories.Where(t => toAdd.Contains(t.TerritoryId)).ToListAsync())
                    {
                        employee.Territories.Add(territory);
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Empleado actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmployeeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", DbErrors.ToSpanish(ex));
                }

                if (ModelState.IsValid)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewData["ReportsTo"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", employee.ReportsTo);
            await LoadTerritoryOptionsAsync(selected);
            return View(employee);
        }

        // Casillas de territorios agrupables por región, marcando los asignados
        private async Task LoadTerritoryOptionsAsync(IEnumerable<string> assigned)
        {
            var assignedSet = assigned.ToHashSet();
            var territories = await _context.Territories.AsNoTracking()
                .OrderBy(t => t.Region.RegionDescription).ThenBy(t => t.TerritoryDescription)
                .Select(t => new { t.TerritoryId, t.TerritoryDescription, t.Region.RegionDescription })
                .ToListAsync();

            ViewBag.Territorios = territories
                .Select(t => new TerritoryOption(t.TerritoryId, t.TerritoryDescription.Trim(),
                    t.RegionDescription.Trim(), assignedSet.Contains(t.TerritoryId)))
                .ToList();
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.BloqueoEliminar = await GetDeleteBlockAsync(id.Value);

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            // Comprobar dependientes antes de borrar; la vista Delete muestra el motivo
            if (await GetDeleteBlockAsync(id) != null)
            {
                return RedirectToAction(nameof(Delete), new { id });
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Empleado eliminado correctamente.";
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
        private async Task<string?> GetDeleteBlockAsync(short id)
        {
            return DbErrors.DependentsMessage("el empleado",
                (await _context.Orders.CountAsync(o => o.EmployeeId == id), "pedido", "pedidos"),
                (await _context.Employees.CountAsync(e => e.ReportsTo == id), "empleado a su cargo", "empleados a su cargo"),
                (await _context.Territories.CountAsync(t => t.Employees.Any(e => e.EmployeeId == id)), "territorio asignado", "territorios asignados"));
        }

        private bool EmployeeExists(short id)
        {
            return _context.Employees.Any(e => e.EmployeeId == id);
        }
    }
}
