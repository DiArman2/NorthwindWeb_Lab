using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace NorthwindWeb.Models;

// Nombres en español para etiquetas y encabezados.
// Se definen aquí (clases parciales + ModelMetadataType) para no editar las
// clases generadas por el scaffold, que se pueden regenerar.

[ModelMetadataType(typeof(CategoryMetadata))]
public partial class Category { }

internal sealed class CategoryMetadata
{
    [Display(Name = "ID")] public object? CategoryId { get; set; }
    [Display(Name = "Nombre")] public object? CategoryName { get; set; }
    [Display(Name = "Descripción")] public object? Description { get; set; }
    [Display(Name = "Imagen")] public object? Picture { get; set; }
}

[ModelMetadataType(typeof(CustomerMetadata))]
public partial class Customer { }

internal sealed class CustomerMetadata
{
    [Display(Name = "Código")] public object? CustomerId { get; set; }
    [Display(Name = "Empresa")] public object? CompanyName { get; set; }
    [Display(Name = "Contacto")] public object? ContactName { get; set; }
    [Display(Name = "Cargo del contacto")] public object? ContactTitle { get; set; }
    [Display(Name = "Dirección")] public object? Address { get; set; }
    [Display(Name = "Ciudad")] public object? City { get; set; }
    [Display(Name = "Región")] public object? Region { get; set; }
    [Display(Name = "Código postal")] public object? PostalCode { get; set; }
    [Display(Name = "País")] public object? Country { get; set; }
    [Display(Name = "Teléfono")] public object? Phone { get; set; }
    [Display(Name = "Fax")] public object? Fax { get; set; }
}

[ModelMetadataType(typeof(EmployeeMetadata))]
public partial class Employee
{
    // Texto para listas desplegables y tablas (no se mapea a la base)
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}

internal sealed class EmployeeMetadata
{
    [Display(Name = "ID")] public object? EmployeeId { get; set; }
    [Display(Name = "Apellido")] public object? LastName { get; set; }
    [Display(Name = "Nombre")] public object? FirstName { get; set; }
    [Display(Name = "Cargo")] public object? Title { get; set; }
    [Display(Name = "Tratamiento")] public object? TitleOfCourtesy { get; set; }
    [Display(Name = "Fecha de nacimiento")] public object? BirthDate { get; set; }
    [Display(Name = "Fecha de contratación")] public object? HireDate { get; set; }
    [Display(Name = "Dirección")] public object? Address { get; set; }
    [Display(Name = "Ciudad")] public object? City { get; set; }
    [Display(Name = "Región")] public object? Region { get; set; }
    [Display(Name = "Código postal")] public object? PostalCode { get; set; }
    [Display(Name = "País")] public object? Country { get; set; }
    [Display(Name = "Teléfono")] public object? HomePhone { get; set; }
    [Display(Name = "Extensión")] public object? Extension { get; set; }
    [Display(Name = "Foto")] public object? Photo { get; set; }
    [Display(Name = "Notas")] public object? Notes { get; set; }
    [Display(Name = "Jefe directo")] public object? ReportsTo { get; set; }
    [Display(Name = "Ruta de la foto")] public object? PhotoPath { get; set; }
    [Display(Name = "Jefe directo")] public object? ReportsToNavigation { get; set; }
    [Display(Name = "Nombre completo")] public object? FullName { get; set; }
}

[ModelMetadataType(typeof(OrderMetadata))]
public partial class Order { }

internal sealed class OrderMetadata
{
    [Display(Name = "N.º de pedido")] public object? OrderId { get; set; }
    [Display(Name = "Cliente")] public object? CustomerId { get; set; }
    [Display(Name = "Empleado")] public object? EmployeeId { get; set; }
    [Display(Name = "Fecha del pedido")] public object? OrderDate { get; set; }
    [Display(Name = "Fecha requerida")] public object? RequiredDate { get; set; }
    [Display(Name = "Fecha de envío")] public object? ShippedDate { get; set; }
    [Display(Name = "Transportista")] public object? ShipVia { get; set; }
    [Display(Name = "Flete")] public object? Freight { get; set; }
    [Display(Name = "Destinatario")] public object? ShipName { get; set; }
    [Display(Name = "Dirección de envío")] public object? ShipAddress { get; set; }
    [Display(Name = "Ciudad de envío")] public object? ShipCity { get; set; }
    [Display(Name = "Región de envío")] public object? ShipRegion { get; set; }
    [Display(Name = "Código postal de envío")] public object? ShipPostalCode { get; set; }
    [Display(Name = "País de envío")] public object? ShipCountry { get; set; }
    [Display(Name = "Cliente")] public object? Customer { get; set; }
    [Display(Name = "Empleado")] public object? Employee { get; set; }
    [Display(Name = "Transportista")] public object? ShipViaNavigation { get; set; }
}

[ModelMetadataType(typeof(OrderDetailMetadata))]
public partial class OrderDetail { }

internal sealed class OrderDetailMetadata
{
    [Display(Name = "Pedido")] public object? OrderId { get; set; }
    [Display(Name = "Producto")] public object? ProductId { get; set; }
    [Display(Name = "Precio unitario")] public object? UnitPrice { get; set; }
    [Display(Name = "Cantidad")] public object? Quantity { get; set; }
    [Display(Name = "Descuento")] public object? Discount { get; set; }
    [Display(Name = "Pedido")] public object? Order { get; set; }
    [Display(Name = "Producto")] public object? Product { get; set; }
}

[ModelMetadataType(typeof(ProductMetadata))]
public partial class Product { }

internal sealed class ProductMetadata
{
    [Display(Name = "ID")] public object? ProductId { get; set; }
    [Display(Name = "Nombre")] public object? ProductName { get; set; }
    [Display(Name = "Proveedor")] public object? SupplierId { get; set; }
    [Display(Name = "Categoría")] public object? CategoryId { get; set; }
    [Display(Name = "Cantidad por unidad")] public object? QuantityPerUnit { get; set; }
    [Display(Name = "Precio unitario")] public object? UnitPrice { get; set; }
    [Display(Name = "Unidades en stock")] public object? UnitsInStock { get; set; }
    [Display(Name = "Unidades pedidas")] public object? UnitsOnOrder { get; set; }
    [Display(Name = "Nivel de reorden")] public object? ReorderLevel { get; set; }
    [Display(Name = "Descontinuado")] public object? Discontinued { get; set; }
    [Display(Name = "Categoría")] public object? Category { get; set; }
    [Display(Name = "Proveedor")] public object? Supplier { get; set; }
}

[ModelMetadataType(typeof(RegionMetadata))]
public partial class Region { }

internal sealed class RegionMetadata
{
    [Display(Name = "ID")] public object? RegionId { get; set; }
    [Display(Name = "Descripción")] public object? RegionDescription { get; set; }
}

[ModelMetadataType(typeof(ShipperMetadata))]
public partial class Shipper { }

internal sealed class ShipperMetadata
{
    [Display(Name = "ID")] public object? ShipperId { get; set; }
    [Display(Name = "Empresa")] public object? CompanyName { get; set; }
    [Display(Name = "Teléfono")] public object? Phone { get; set; }
}

[ModelMetadataType(typeof(SupplierMetadata))]
public partial class Supplier { }

internal sealed class SupplierMetadata
{
    [Display(Name = "ID")] public object? SupplierId { get; set; }
    [Display(Name = "Empresa")] public object? CompanyName { get; set; }
    [Display(Name = "Contacto")] public object? ContactName { get; set; }
    [Display(Name = "Cargo del contacto")] public object? ContactTitle { get; set; }
    [Display(Name = "Dirección")] public object? Address { get; set; }
    [Display(Name = "Ciudad")] public object? City { get; set; }
    [Display(Name = "Región")] public object? Region { get; set; }
    [Display(Name = "Código postal")] public object? PostalCode { get; set; }
    [Display(Name = "País")] public object? Country { get; set; }
    [Display(Name = "Teléfono")] public object? Phone { get; set; }
    [Display(Name = "Fax")] public object? Fax { get; set; }
    [Display(Name = "Sitio web")] public object? Homepage { get; set; }
}

[ModelMetadataType(typeof(TerritoryMetadata))]
public partial class Territory { }

internal sealed class TerritoryMetadata
{
    [Display(Name = "Código")] public object? TerritoryId { get; set; }
    [Display(Name = "Descripción")] public object? TerritoryDescription { get; set; }
    [Display(Name = "Región")] public object? RegionId { get; set; }
    [Display(Name = "Región")] public object? Region { get; set; }
}

[ModelMetadataType(typeof(UsStateMetadata))]
public partial class UsState { }

internal sealed class UsStateMetadata
{
    [Display(Name = "ID")] public object? StateId { get; set; }
    [Display(Name = "Nombre")] public object? StateName { get; set; }
    [Display(Name = "Abreviatura")] public object? StateAbbr { get; set; }
    [Display(Name = "Región")] public object? StateRegion { get; set; }
}
