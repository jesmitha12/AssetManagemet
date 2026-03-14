using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("Vendor")]
public partial class Vendor
{
    [Key]
    public int VdId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string VdName { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? VdType { get; set; }

    public int? VdAtypeId { get; set; }

    public DateOnly? VdFrom { get; set; }

    public DateOnly? VdTo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? VdAddr { get; set; }

    [InverseProperty("AmMake")]
    public virtual ICollection<AssetMaster> AssetMasters { get; set; } = new List<AssetMaster>();

    [InverseProperty("PdVendor")]
    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    [ForeignKey("VdAtypeId")]
    [InverseProperty("Vendors")]
    public virtual AssetType? VdAtype { get; set; }
}
