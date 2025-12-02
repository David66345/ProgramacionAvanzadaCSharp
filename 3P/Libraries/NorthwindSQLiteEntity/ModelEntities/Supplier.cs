using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindSQLiteEntity
{
  [Table("Suppliers")]
  [Index("CompanyName", Name = "CompanyNameSuppliers")]
  [Index("PostalCode", Name = "PostalCodeSuppliers")]
  public partial class Supplier
  {
    public Supplier()
    {
      Products = new HashSet<Product>();
    }

    [Key]
    [Required]
    [Column(TypeName = "int")]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "El campo 'Company Name' es obligatorio")]
    [Column(TypeName = "nvarchar (40)")]
    [StringLength(40)]  
    public string CompanyName { get; set; } = null!;

    [Required(ErrorMessage = "El campo 'Contact Name' es obligatorio")]
    [Column(TypeName = "nvarchar (30)")]
    [StringLength(30)]
    public string? ContactName { get; set; }

    [Column(TypeName = "nvarchar (30)")]
    [StringLength(30)]
    public string? ContactTitle { get; set; }
    
    [Column(TypeName = "nvarchar (60)")]
    [StringLength(60)]
    public string? Address { get; set; }
    
    [Column(TypeName = "nvarchar (15)")]
    [StringLength(15)]
    public string? City { get; set; }
    
    [Column(TypeName = "nvarchar (15)")]
    [StringLength(15)]
    public string? Region { get; set; }
    
    [Column(TypeName = "nvarchar (10)")]
    [StringLength(10)]
    public string? PostalCode { get; set; }
    
    [Column(TypeName = "nvarchar (15)")]
    [StringLength(15)]
    public string? Country { get; set; }
    
    [Required(ErrorMessage = "El campo 'phone' es obligatorio")]
    [Column(TypeName = "nvarchar (24)")]
    [StringLength(24)]
    [RegularExpression(@"^[0-9 ().\-]{0,16}$", ErrorMessage = "El campo 'phone' debe contener un máximo de 10 caracteres, incluyendo números, paréntesis, guiones o puntos")]
    public string? Phone { get; set; }
    
    [Column(TypeName = "nvarchar (24)")]
    [StringLength(24)]
    public string? Fax { get; set; }
    [Column(TypeName = "ntext")]
    public string? HomePage { get; set; }

    [InverseProperty("Supplier")]
    public virtual ICollection<Product> Products { get; set; }
  }
}
