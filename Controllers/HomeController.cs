using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;

namespace NorthwindWeb.Controllers;

public class HomeController : Controller
{
    private readonly NorthwindContext _context;

    public HomeController(NorthwindContext context) => _context = context;

    // Panel de inicio: una tarjeta por módulo con su total de registros
    public async Task<IActionResult> Index()
    {
        // Un COUNT por tabla, ejecutado en la base de datos
        var totals = new Dictionary<string, int>
        {
            ["Orders"] = await _context.Orders.CountAsync(),
            ["OrderDetails"] = await _context.OrderDetails.CountAsync(),
            ["Customers"] = await _context.Customers.CountAsync(),
            ["Shippers"] = await _context.Shippers.CountAsync(),
            ["Products"] = await _context.Products.CountAsync(),
            ["Categories"] = await _context.Categories.CountAsync(),
            ["Suppliers"] = await _context.Suppliers.CountAsync(),
            ["Employees"] = await _context.Employees.CountAsync(),
            ["Territories"] = await _context.Territories.CountAsync(),
            ["Regions"] = await _context.Regions.CountAsync(),
            ["UsStates"] = await _context.UsStates.CountAsync(),
        };

        var model = ModuleCatalog.All
            .Select(m => new ModuleSummary(m, totals[m.Controller]))
            .ToList();
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
