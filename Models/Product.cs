using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Models;

[Table("products")]
[Index("CategoryId", Name = "ix_products_category_id")]
[Index("SupplierId", Name = "ix_products_supplier_id")]
public partial class Product
{
    [Key]
    [Column("product_id")]
    public short ProductId { get; set; }

    [Column("product_name")]
    [StringLength(40)]
    public string ProductName { get; set; } = null!;

    [Column("supplier_id")]
    public short? SupplierId { get; set; }

    [Column("category_id")]
    public short? CategoryId { get; set; }

    [Column("quantity_per_unit")]
    [StringLength(20)]
    public string? QuantityPerUnit { get; set; }

    [Column("unit_price")]
    [Precision(10, 2)]
    public decimal? UnitPrice { get; set; }

    [Column("units_in_stock")]
    public short? UnitsInStock { get; set; }

    [Column("units_on_order")]
    public short? UnitsOnOrder { get; set; }

    [Column("reorder_level")]
    public short? ReorderLevel { get; set; }

    [Column("discontinued")]
    public bool Discontinued { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Products")]
    public virtual Category? Category { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("Products")]
    public virtual Supplier? Supplier { get; set; }
}
