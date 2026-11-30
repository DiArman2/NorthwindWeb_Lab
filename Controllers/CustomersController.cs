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
    public class CustomersController : Controller
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Customers (paginado de 5 en 5)
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var query = _context.Customers.AsNoTracking()
                .OrderBy(c => c.CompanyName);
            await LoadIndicatorsAsync();
            return View(await PaginatedList<Customer>.CreateAsync(query, pageNumber));
        }

        // Indicadores del módulo (calculados en la base de datos)
        private async Task LoadIndicatorsAsync()
        {
            ViewBag.TotalRegistros = await _context.Customers.CountAsync();
            ViewBag.TotalPaises = await _context.Customers
                .Where(c => c.Country != null)
                .Select(c => c.Country)
                .Distinct()
                .CountAsync();

            // Top 5 de países: GROUP BY + LIMIT en la base de datos
            var porPais = await _context.Customers
                .Where(c => c.Country != null)
                .GroupBy(c => c.Country!)
                .Select(g => new { Nombre = g.Key, Total = g.Count() })
                .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
                .Take(5)
                .ToListAsync();
            ViewBag.PorPais = porPais.Select(g => new KeyValuePair<string, int>(g.Nombre, g.Total)).ToList();
            ViewBag.PaisTop = porPais.FirstOrDefault()?.Nombre ?? "—";
            ViewBag.PaisTopTotal = porPais.FirstOrDefault()?.Total ?? 0;

            // Ciudad con más clientes
            var ciudadTop = await _context.Customers
                .Where(c => c.City != null)
                .GroupBy(c => c.City!)
                .Select(g => new { Nombre = g.Key, Total = g.Count() })
                .OrderByDescending(g => g.Total).ThenBy(g => g.Nombre)
                .FirstOrDefaultAsync();
            ViewBag.CiudadTop = ciudadTop?.Nombre ?? "—";
            ViewBag.CiudadTopTotal = ciudadTop?.Total ?? 0;
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            // El código lo escribe el usuario: normalizar y validar que no exista
            customer.CustomerId = customer.CustomerId?.Trim().ToUpperInvariant()!;
            if (!string.IsNullOrEmpty(customer.CustomerId)
                && await _context.Customers.AnyAsync(c => c.CustomerId == customer.CustomerId))
            {
                ModelState.AddModelError(nameof(Customer.CustomerId),
                    $"Ya existe un cliente con el código {customer.CustomerId}.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(customer);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cliente creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    // Respaldo si otro usuario creó el mismo código entre la validación y el guardado
                    _context.Entry(customer).State = EntityState.Detached;
                    ModelState.AddModelError("", DbErrors.ToSpanish(ex));
                }
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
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
            return View(customer);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            ViewBag.BloqueoEliminar = await GetDeleteBlockAsync(id);

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            // Comprobar dependientes antes de borrar; la vista Delete muestra el motivo
            if (await GetDeleteBlockAsync(id) != null)
            {
                return RedirectToAction(nameof(Delete), new { id });
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cliente eliminado correctamente.";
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
            return DbErrors.DependentsMessage("el cliente",
                (await _context.Orders.CountAsync(o => o.CustomerId == id), "pedido", "pedidos"));
        }

        private bool CustomerExists(string id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
