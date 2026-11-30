# NorthwindWeb - ASP.NET Core MVC (.NET 10) con PostgreSQL

Autor: Diego Armando Parraga Quinteros.
Laboratorio ESPE (Sede Santo Domingo): Conexión a datos Northwind integral.

Aplicación web con el enfoque Database First sobre la base de datos Northwind. Incluye los 11 módulos de la base con CRUD completo, validaciones en español, paginación de 5 registros por página, indicadores calculados con LINQ y navegación agrupada.

## Tecnologías

| Componente | Versión |
|---|---|
| .NET SDK | 10.0 |
| ASP.NET Core MVC | 10.0 |
| Entity Framework Core | 10.0.3 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.0 |
| PostgreSQL | 16 o superior |
| Bootstrap | 5.3 (incluido en `wwwroot/lib`) |

## Funcionalidades

- CRUD de 11 módulos: Pedidos, Detalle de pedidos, Clientes, Transportistas, Productos, Categorías, Proveedores, Empleados, Territorios, Regiones y Estados de EE. UU.
- Paginación del lado del servidor de 5 registros por página (`PaginatedList<T>` con `OrderBy`, `Skip`, `Take` y `CountAsync`), con indicador "Mostrando 6-10 de N registros".
- Indicadores por módulo calculados en la base de datos con LINQ y mostrados con `ViewBag` (totales, promedios, agrupaciones).
- Validaciones con DataAnnotations y reglas entre campos, todas con mensajes en español.
- Eliminación segura: antes de borrar se cuentan los registros dependientes y se muestra un mensaje claro; la `DbUpdateException` queda como respaldo.
- Asignación de territorios a empleados (relación muchos a muchos).
- Menú agrupado (Ventas, Catálogo y Personal) y panel de inicio con el total de cada módulo.

## Requisitos previos

- .NET 10 SDK
- PostgreSQL 16 o superior y pgAdmin
- `pg_restore` de PostgreSQL 17 o superior (el respaldo usa el formato de archivo 1.16; pgAdmin reciente lo incluye)

## 1. Restaurar la base de datos

El respaldo está en `Database/NorthwindWeb.backup` (formato Custom de `pg_dump`) y contiene las 12 tablas de Northwind con sus datos.

Opción A: pgAdmin

1. Crea una base de datos vacía llamada `NorthwindWeb` (respeta las mayúsculas).
2. Haz clic derecho sobre `NorthwindWeb`, elige **Restore** y selecciona `Database/NorthwindWeb.backup`.
3. En **Do not save** activa **Owner** y **Privileges** y pulsa **Restore**.

Opción B: terminal

```powershell
createdb -U postgres NorthwindWeb
pg_restore -U postgres -d NorthwindWeb --no-owner --no-privileges Database/NorthwindWeb.backup
```

Para comprobar la restauración:

```sql
SELECT 'orders' AS tabla, COUNT(*) AS filas FROM orders
UNION ALL SELECT 'order_details', COUNT(*) FROM order_details
UNION ALL SELECT 'customers', COUNT(*) FROM customers
UNION ALL SELECT 'products', COUNT(*) FROM products
UNION ALL SELECT 'categories', COUNT(*) FROM categories
UNION ALL SELECT 'employees', COUNT(*) FROM employees
UNION ALL SELECT 'shippers', COUNT(*) FROM shippers
UNION ALL SELECT 'suppliers', COUNT(*) FROM suppliers
UNION ALL SELECT 'territories', COUNT(*) FROM territories
UNION ALL SELECT 'region', COUNT(*) FROM region
UNION ALL SELECT 'us_states', COUNT(*) FROM us_states;
```

Valores esperados: orders 830, order_details 2155, customers 91, products 77, categories 8, employees 9, shippers 6, suppliers 29, territories 53, region 4 y us_states 51.

## 2. Configurar la conexión

La cadena de conexión no se guarda en el repositorio. Se almacena como secreto de usuario (`dotnet user-secrets`), fuera de `appsettings.json`. Desde la carpeta que contiene `NorthwindWeb.csproj`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=NorthwindWeb;Username=postgres;Password=TU_CLAVE"
```

Cambia `Username` y `Password` por las credenciales de tu instalación de PostgreSQL. El proyecto ya tiene su `UserSecretsId`, por lo que no hace falta ejecutar `dotnet user-secrets init`.

## 3. Ejecutar la aplicación

```powershell
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Abre http://localhost:5165. El perfil `http` ejecuta la aplicación en el entorno Development, que es el que carga los secretos de usuario.

## Estructura del proyecto

- `Models/` y `Data/`: entidades y `NorthwindContext`, generados con `dotnet ef dbcontext scaffold`. `ModelMetadata.cs` agrega las etiquetas y reglas de validación sin modificar las clases generadas.
- `Controllers/` y `Views/`: un controlador y sus cinco vistas (Index, Details, Create, Edit y Delete) por módulo, más las vistas compartidas (`_Pager`, `_Alerts`, `_DeleteWarning`).
- `Helpers/`: traducción de mensajes de validación y de errores de la base de datos al español.
- `wwwroot/`: estilos propios (`css/site.css`) sobre Bootstrap.
- `Database/`: respaldo de la base de datos.

## Cómo se generó el código

Scaffold Database First:

```powershell
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context NorthwindContext --context-dir Data --data-annotations --no-onconfiguring --force
```

Controladores y vistas con Code Generator (se repite por modelo; con PostgreSQL es necesario indicar el proveedor):

```powershell
dotnet aspnet-codegenerator controller -name CategoriesController -m Category -dc NorthwindContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries --databaseProvider postgres -f
```

Los paquetes de EF Core y Npgsql se fijan en la serie 10.x, porque las versiones 11.0.0 solo son compatibles con net11.0.

## Notas

- `employee_territories` es una tabla puente con solo dos claves foráneas. EF Core no genera una clase para ella y la representa como relación muchos a muchos entre `Employee` y `Territory`; se administra desde Empleados.
- `OrderDetails` tiene clave primaria compuesta (`order_id`, `product_id`), por lo que su controlador y sus vistas se escribieron a mano.
- Las columnas de imagen (`Picture` y `Photo`) no se editan en los formularios, y la imagen existente se conserva al guardar.
- La aplicación usa la cultura `es-EC` para números y fechas.
