using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace NorthwindWeb.Models;

// Nombres en español y reglas de validación (Required, Range, RegularExpression).
// Se definen aquí (clases parciales + ModelMetadataType) para no editar las
// clases generadas por el scaffold, que se pueden regenerar. Los [StringLength]
// ya vienen del scaffold con la longitud de cada columna y no se repiten aquí.

[ModelMetadataType(typeof(CategoryMetadata))]
public partial class Category { }

internal sealed class CategoryMetadata
{
    [Display(Name = "ID")] public object? CategoryId { get; set; }
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [Display(Name = "Nombre")] public object? CategoryName { get; set; }
    [Display(Name = "Descripción")] public object? Description { get; set; }
    [Display(Name = "Imagen")] public object? Picture { get; set; }
}

[ModelMetadataType(typeof(CustomerMetadata))]
public partial class Customer { }

internal sealed class CustomerMetadata
{
    [Required(ErrorMessage = "El código del cliente es obligatorio.")]
    [RegularExpression("^[A-Za-z0-9]{5}$", ErrorMessage = "El código debe tener exactamente 5 letras o números (por ejemplo, ALFKI).")]
    [Display(Name = "Código")] public object? CustomerId { get; set; }
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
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
public partial class Employee : IValidatableObject
{
    // Texto para listas desplegables y tablas (no se mapea a la base)
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";

    // Reglas entre campos
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BirthDate != null && HireDate != null && HireDate <= BirthDate)
            yield return new ValidationResult(
                "La fecha de contratación debe ser posterior a la fecha de nacimiento.", [nameof(HireDate)]);

        if (ReportsTo != null && EmployeeId != 0 && ReportsTo == EmployeeId)
            yield return new ValidationResult(
                "Un empleado no puede ser su propio jefe directo.", [nameof(ReportsTo)]);
    }
}

internal sealed class EmployeeMetadata
{
    [Display(Name = "ID")] public object? EmployeeId { get; set; }
    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [Display(Name = "Apellido")] public object? LastName { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio.")]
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
public partial class Order : IValidatableObject
{
    // Reglas entre campos: las fechas no pueden ser anteriores al pedido
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (OrderDate != null && RequiredDate != null && RequiredDate < OrderDate)
            yield return new ValidationResult(
                "La fecha requerida no puede ser anterior a la fecha del pedido.", [nameof(RequiredDate)]);

        if (OrderDate != null && ShippedDate != null && ShippedDate < OrderDate)
            yield return new ValidationResult(
                "La fecha de envío no puede ser anterior a la fecha del pedido.", [nameof(ShippedDate)]);
    }
}

internal sealed class OrderMetadata
{
    [Display(Name = "N.º de pedido")] public object? OrderId { get; set; }
    [Display(Name = "Cliente")] public object? CustomerId { get; set; }
    [Display(Name = "Empleado")] public object? EmployeeId { get; set; }
    [Display(Name = "Fecha del pedido")] public object? OrderDate { get; set; }
    [Display(Name = "Fecha requerida")] public object? RequiredDate { get; set; }
    [Display(Name = "Fecha de envío")] public object? ShippedDate { get; set; }
    [Display(Name = "Transportista")] public object? ShipVia { get; set; }
    [Range(0, 99999999.99, ErrorMessage = "El flete no puede ser negativo.")]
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
    [Range(0, 99999999.99, ErrorMessage = "El precio unitario no puede ser negativo.")]
    [Display(Name = "Precio unitario")] public object? UnitPrice { get; set; }
    [Range(1, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
    [Display(Name = "Cantidad")] public object? Quantity { get; set; }
    [Range(0.0, 1.0, ErrorMessage = "El descuento debe estar entre 0 y 1 (por ejemplo, 0,15 = 15 %).")]
    [Display(Name = "Descuento")] public object? Discount { get; set; }
    [Display(Name = "Pedido")] public object? Order { get; set; }
    [Display(Name = "Producto")] public object? Product { get; set; }
}

[ModelMetadataType(typeof(ProductMetadata))]
public partial class Product { }

internal sealed class ProductMetadata
{
    [Display(Name = "ID")] public object? ProductId { get; set; }
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [Display(Name = "Nombre")] public object? ProductName { get; set; }
    [Display(Name = "Proveedor")] public object? SupplierId { get; set; }
    [Display(Name = "Categoría")] public object? CategoryId { get; set; }
    [Display(Name = "Cantidad por unidad")] public object? QuantityPerUnit { get; set; }
    [Range(0, 99999999.99, ErrorMessage = "El precio unitario no puede ser negativo.")]
    [Display(Name = "Precio unitario")] public object? UnitPrice { get; set; }
    [Range(0, short.MaxValue, ErrorMessage = "El campo {0} no puede ser negativo.")]
    [Display(Name = "Unidades en stock")] public object? UnitsInStock { get; set; }
    [Range(0, short.MaxValue, ErrorMessage = "El campo {0} no puede ser negativo.")]
    [Display(Name = "Unidades pedidas")] public object? UnitsOnOrder { get; set; }
    [Range(0, short.MaxValue, ErrorMessage = "El campo {0} no puede ser negativo.")]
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
    [Required(ErrorMessage = "La descripción de la región es obligatoria.")]
    [Display(Name = "Descripción")] public object? RegionDescription { get; set; }
}

[ModelMetadataType(typeof(ShipperMetadata))]
public partial class Shipper { }

internal sealed class ShipperMetadata
{
    [Display(Name = "ID")] public object? ShipperId { get; set; }
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
    [Display(Name = "Empresa")] public object? CompanyName { get; set; }
    [Display(Name = "Teléfono")] public object? Phone { get; set; }
}

[ModelMetadataType(typeof(SupplierMetadata))]
public partial class Supplier { }

internal sealed class SupplierMetadata
{
    [Display(Name = "ID")] public object? SupplierId { get; set; }
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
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
    [Required(ErrorMessage = "El código del territorio es obligatorio.")]
    [RegularExpression("^[0-9]{1,20}$", ErrorMessage = "El código del territorio solo admite números.")]
    [Display(Name = "Código")] public object? TerritoryId { get; set; }
    [Required(ErrorMessage = "La descripción del territorio es obligatoria.")]
    [Display(Name = "Descripción")] public object? TerritoryDescription { get; set; }
    [Required(ErrorMessage = "Seleccione una región.")]
    [Display(Name = "Región")] public object? RegionId { get; set; }
    [Display(Name = "Región")] public object? Region { get; set; }
}

[ModelMetadataType(typeof(UsStateMetadata))]
public partial class UsState { }

internal sealed class UsStateMetadata
{
    [Display(Name = "ID")] public object? StateId { get; set; }
    [Display(Name = "Nombre")] public object? StateName { get; set; }
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "La abreviatura debe tener 2 letras (por ejemplo, CA).")]
    [Display(Name = "Abreviatura")] public object? StateAbbr { get; set; }
    [Display(Name = "Región")] public object? StateRegion { get; set; }
}
