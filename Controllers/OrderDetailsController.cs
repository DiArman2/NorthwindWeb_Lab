using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;

namespace NorthwindWeb.Controllers;

public class OrderDetailsController : Controller
{
    private readonly NorthwindContext _context;

    public OrderDetailsController(NorthwindContext context) => _context = context;

    // Lista paginada de 5 en 5
    public async Task<IActionResult> Index(int? pageNumber)
    {
        var query = _context.OrderDetails.AsNoTracking()
            .Include(o => o.Order)
            .Include(o => o.Product)
            .OrderBy(o => o.OrderId).ThenBy(o => o.ProductId);
        await LoadIndicatorsAsync();
        return View(await PaginatedList<OrderDetail>.CreateAsync(query, pageNumber));
    }

    // Indicadores del módulo (calculados en la base de datos)
    private async Task LoadIndicatorsAsync()
    {
        ViewBag.TotalRegistros = await _context.OrderDetails.CountAsync();
        ViewBag.CantidadVendida = await _context.OrderDetails.SumAsync(o => (int)o.Quantity);
        ViewBag.MontoTotal = await _context.OrderDetails
            .SumAsync(o => o.UnitPrice * o.Quantity * (1 - o.Discount));
    }

    public async Task<IActionResult> Details(short? orderId, short? productId)
    {
        var item = await FindWithRelations(orderId, productId);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create()
    {
        LoadLists();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
    {
        // Validación de clave compuesta duplicada
        if (await _context.OrderDetails.AnyAsync(o =>
                o.OrderId == orderDetail.OrderId && o.ProductId == orderDetail.ProductId))
            ModelState.AddModelError("", "Ese producto ya existe en el pedido seleccionado.");

        if (ModelState.IsValid)
        {
            _context.Add(orderDetail);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        LoadLists(orderDetail);
        return View(orderDetail);
    }

    public async Task<IActionResult> Edit(short? orderId, short? productId)
    {
        var item = await FindWithRelations(orderId, productId);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(short orderId, short productId,
        [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
    {
        if (orderId != orderDetail.OrderId || productId != orderDetail.ProductId)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(orderDetail);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.OrderDetails.AnyAsync(o =>
                        o.OrderId == orderId && o.ProductId == productId))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        var full = await FindWithRelations(orderId, productId);
        return View(full ?? orderDetail);
    }

    public async Task<IActionResult> Delete(short? orderId, short? productId)
    {
        var item = await FindWithRelations(orderId, productId);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(short orderId, short productId)
    {
        var item = await _context.OrderDetails.FindAsync(orderId, productId);
        if (item != null)
        {
            _context.OrderDetails.Remove(item);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<OrderDetail?> FindWithRelations(short? orderId, short? productId)
    {
        if (orderId == null || productId == null) return null;
        return await _context.OrderDetails
            .Include(o => o.Order).Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.ProductId == productId);
    }

    private void LoadLists(OrderDetail? selected = null)
    {
        ViewData["OrderId"] = new SelectList(_context.Orders.OrderBy(o => o.OrderId),
            "OrderId", "OrderId", selected?.OrderId);
        ViewData["ProductId"] = new SelectList(_context.Products.OrderBy(p => p.ProductName),
            "ProductId", "ProductName", selected?.ProductId);
    }
}