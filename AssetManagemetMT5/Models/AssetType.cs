using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("AssetType")]
public partial class AssetType
{
    [Key]
    public int AtId { get; set; }

    [StringLength(50)]
   
    public string AtName { get; set; } = null!;

    [StringLength(10)]

    public string? Class { get; set; }

    
    // Navigation property
    [JsonIgnore]
    public virtual ICollection<AssetDefinition> AssetDefinitions { get; set; } = new List<AssetDefinition>();

    [JsonIgnore]
    public virtual ICollection<AssetMaster> AssetMasters { get; set; } = new List<AssetMaster>();


    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();


    public virtual ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}
