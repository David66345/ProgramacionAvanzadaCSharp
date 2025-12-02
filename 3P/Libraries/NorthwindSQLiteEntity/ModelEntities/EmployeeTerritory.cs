using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindSQLiteEntity
{
  [Table("EmployeeTerritories")]
  [Keyless]
  public partial class EmployeeTerritory
  {
    [Required]
    [Column(TypeName = "int")]
    public int EmployeeId { get; set; }

    [Required]
    [Column(TypeName = "nvarchar")]
    [StringLength(15)]
    public string TerritoryId { get; set; } = null!;
  }
}
