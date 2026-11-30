using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Models;

[Table("territories")]
[Index("RegionId", Name = "ix_territories_region_id")]
public partial class Territory
{
    [Key]
    [Column("territory_id")]
    [StringLength(20)]
    public string TerritoryId { get; set; } = null!;

    [Column("territory_description")]
    [StringLength(60)]
    public string TerritoryDescription { get; set; } = null!;

    [Column("region_id")]
    public short RegionId { get; set; }

    [ForeignKey("RegionId")]
    [InverseProperty("Territories")]
    public virtual Region Region { get; set; } = null!;

    [ForeignKey("TerritoryId")]
    [InverseProperty("Territories")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
