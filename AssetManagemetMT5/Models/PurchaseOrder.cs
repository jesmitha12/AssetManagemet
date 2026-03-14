using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("PurchaseOrder")]
public partial class PurchaseOrder
{
    [Key]
    public int PdId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string PdOrderNo { get; set; } = null!;

    public int PdAdId { get; set; }

    public int PdTypeId { get; set; }

    public int PdQty { get; set; }

    public int PdVendorId { get; set; }

    public DateOnly? PdDate { get; set; }

    [Column("PdDDate")]
    public DateOnly? PdDdate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PdStatus { get; set; }

    [ForeignKey("PdAdId")]
    [InverseProperty("PurchaseOrders")]
    public virtual AssetDefinition PdAd { get; set; } = null!;

    [ForeignKey("PdTypeId")]
    [InverseProperty("PurchaseOrders")]
    public virtual AssetType PdType { get; set; } = null!;

    [ForeignKey("PdVendorId")]
    [InverseProperty("PurchaseOrders")]
    public virtual Vendor PdVendor { get; set; } = null!;
}
