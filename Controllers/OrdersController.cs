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
    public class OrdersController : Controller
    {
        private readonly NorthwindContext _context;

        public OrdersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Orders (paginado de 5 en 5)
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var query = _context.Orders.AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .OrderBy(o => o.OrderId);
            await LoadIndicatorsAsync();
            return View(await PaginatedList<Order>.CreateAsync(query, pageNumber));
        }

        // Indicadores del módulo (calculados en la base de datos)
        private async Task LoadIndicatorsAsync()
        {
            ViewBag.TotalRegistros = await _context.Orders.CountAsync();
            ViewBag.FletePromedio = await _context.Orders.AverageAsync(o => o.Freight) ?? 0m;
            ViewBag.SinEnviar = await _context.Orders.CountAsync(o => o.ShippedDate == null);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.CompanyName), "CustomerId", "CompanyName");
            ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName");
            ViewData["ShipVia"] = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.CompanyName), "CustomerId", "CompanyName", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.CompanyName), "CustomerId", "CompanyName", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.CompanyName), "CustomerId", "CompanyName", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees.OrderBy(e => e.FirstName).ThenBy(e => e.LastName), "EmployeeId", "FullName", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers.OrderBy(s => s.CompanyName), "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.BloqueoEliminar = await GetDeleteBlockAsync(id.Value);

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            // Comprobar dependientes antes de borrar; la vista Delete muestra el motivo
            if (await GetDeleteBlockAsync(id) != null)
            {
                return RedirectToAction(nameof(Delete), new { id });
            }

            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                try
                {
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Pedido eliminado correctamente.";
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
            return DbErrors.DependentsMessage("el pedido",
                (await _context.OrderDetails.CountAsync(d => d.OrderId == id), "línea de detalle", "líneas de detalle"));
        }

        private bool OrderExists(short id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
