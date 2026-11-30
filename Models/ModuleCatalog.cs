namespace NorthwindWeb.Models;

// Módulo de la aplicación: controlador, nombre visible, grupo del menú y descripción
public record ModuleInfo(string Controller, string Name, string Group, string Description);

// Módulo con su total de registros, para las tarjetas del panel de inicio
public record ModuleSummary(ModuleInfo Module, int Total);

// Fuente única de módulos para el menú (_Layout) y el panel de inicio (Home)
public static class ModuleCatalog
{
    public static readonly IReadOnlyList<string> Groups = ["Ventas", "Catálogo", "Personal"];

    public static readonly IReadOnlyList<ModuleInfo> All =
    [
        new("Orders", "Pedidos", "Ventas", "Pedidos de clientes y datos de envío"),
        new("OrderDetails", "Detalle de pedidos", "Ventas", "Productos, cantidades y descuentos por pedido"),
        new("Customers", "Clientes", "Ventas", "Empresas cliente y sus contactos"),
        new("Shippers", "Transportistas", "Ventas", "Empresas que realizan los envíos"),
        new("Products", "Productos", "Catálogo", "Productos, precios y existencias"),
        new("Categories", "Categorías", "Catálogo", "Clasificación de los productos"),
        new("Suppliers", "Proveedores", "Catálogo", "Empresas que abastecen los productos"),
        new("Employees", "Empleados", "Personal", "Personal de la empresa"),
        new("Territories", "Territorios", "Personal", "Territorios de venta"),
        new("Regions", "Regiones", "Personal", "Regiones que agrupan territorios"),
        new("UsStates", "Estados de EE. UU.", "Personal", "Estados y su región geográfica"),
    ];

    public static IEnumerable<ModuleInfo> InGroup(string group) => All.Where(m => m.Group == group);
}
