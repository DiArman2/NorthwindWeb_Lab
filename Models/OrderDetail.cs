using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Models;

[PrimaryKey("OrderId", "ProductId")]
[Table("order_details")]
[Index("ProductId", Name = "ix_order_details_product_id")]
public partial class OrderDetail
{
    [Key]
    [Column("order_id")]
    public short OrderId { get; set; }

    [Key]
    [Column("product_id")]
    public short ProductId { get; set; }

    [Column("unit_price")]
    [Precision(10, 2)]
    public decimal UnitPrice { get; set; }

    [Column("quantity")]
    public short Quantity { get; set; }

    [Column("discount")]
    [Precision(4, 3)]
    public decimal Discount { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderDetails")]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("OrderDetails")]
    public virtual Product Product { get; set; } = null!;
}
