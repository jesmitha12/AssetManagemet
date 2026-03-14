using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("AssetDefinition")]
public partial class AssetDefinition
{
    [Key]
    public int AdId { get; set; }

    [StringLength(100)]
    public string AdName { get; set; } = null!;

    public int AdTypeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? AdClass { get; set; }

    [ForeignKey("AdTypeId")]
    
    [JsonIgnore] // prevents circular reference 
    public virtual AssetType? AdType { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<AssetMaster> AssetMasters { get; set; } = new List<AssetMaster>();

  
    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}
