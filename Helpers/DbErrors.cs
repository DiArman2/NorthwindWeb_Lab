using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace NorthwindWeb.Helpers;

// Mensajes en español para errores de base de datos y borrados bloqueados
public static class DbErrors
{
    // Tabla hija de cada clave foránea, para explicar qué registros bloquean la operación
    private static readonly Dictionary<string, string> ChildTables = new()
    {
        ["fk_employee_territories_employees"] = "asignaciones de territorios",
        ["fk_employee_territories_territories"] = "asignaciones de territorios",
        ["fk_employees_employees"] = "empleados que le reportan",
        ["fk_order_details_orders"] = "líneas de detalle de pedido",
        ["fk_order_details_products"] = "líneas de detalle de pedido",
        ["fk_orders_customers"] = "pedidos",
        ["fk_orders_employees"] = "pedidos",
        ["fk_orders_shippers"] = "pedidos",
        ["fk_products_categories"] = "productos",
        ["fk_products_suppliers"] = "productos",
        ["fk_territories_region"] = "territorios",
    };

    // Traduce una DbUpdateException de PostgreSQL a un mensaje claro
    public static string ToSpanish(DbUpdateException ex, bool deleting = false)
    {
        if (ex.InnerException is not PostgresException pg)
            return "No se pudo guardar el cambio en la base de datos. Verifique los datos e intente nuevamente.";

        return pg.SqlState switch
        {
            PostgresErrorCodes.ForeignKeyViolation when deleting =>
                $"No se puede eliminar el registro porque existen {ChildName(pg.ConstraintName)} que dependen de él.",
            PostgresErrorCodes.ForeignKeyViolation =>
                "El registro relacionado que seleccionó ya no existe. Actualice la página y elija otro.",
            PostgresErrorCodes.UniqueViolation =>
                "Ya existe un registro con esa clave. Use un valor diferente.",
            PostgresErrorCodes.NotNullViolation =>
                $"Falta un valor obligatorio ({pg.ColumnName}).",
            PostgresErrorCodes.StringDataRightTruncation =>
                "Uno de los valores supera la longitud permitida.",
            PostgresErrorCodes.NumericValueOutOfRange =>
                "Uno de los valores numéricos está fuera del rango permitido.",
            _ => "No se pudo guardar el cambio en la base de datos. Verifique los datos e intente nuevamente."
        };
    }

    // Mensaje que impide borrar un registro con dependientes; null si se puede borrar
    public static string? DependentsMessage(string entity, params (int Count, string Singular, string Plural)[] dependents)
    {
        var found = dependents
            .Where(d => d.Count > 0)
            .Select(d => $"{d.Count} {(d.Count == 1 ? d.Singular : d.Plural)}")
            .ToList();

        if (found.Count == 0)
            return null;

        var list = found.Count == 1
            ? found[0]
            : string.Join(", ", found.SkipLast(1)) + " y " + found[^1];
        return $"No se puede eliminar {entity} porque tiene {list}. Elimine o reasigne primero esos registros.";
    }

    private static string ChildName(string? constraint) =>
        constraint != null && ChildTables.TryGetValue(constraint, out var name) ? name : "otros registros";
}
