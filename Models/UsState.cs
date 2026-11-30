using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Models;

[Table("us_states")]
public partial class UsState
{
    [Key]
    [Column("state_id")]
    public short StateId { get; set; }

    [Column("state_name")]
    [StringLength(100)]
    public string? StateName { get; set; }

    [Column("state_abbr")]
    [StringLength(2)]
    public string? StateAbbr { get; set; }

    [Column("state_region")]
    [StringLength(50)]
    public string? StateRegion { get; set; }
}
