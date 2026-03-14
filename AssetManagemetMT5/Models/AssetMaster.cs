using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("AssetMaster")]
[Index("AmSnumber", Name = "UQ__AssetMas__91D393B49970D100", IsUnique = true)]
public partial class AssetMaster
{
    [Key]
    public int AmId { get; set; }

    public int AmAtypeId { get; set; }

    public int AmMakeId { get; set; }

    public int AmAdId { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? AmModel { get; set; }

    [Column("AmSNumber")]
    [StringLength(20)]
    [Unicode(false)]
    public string? AmSnumber { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? AmMyYear { get; set; }

    [Column("AmPDate")]
    public DateOnly? AmPdate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AmWarranty { get; set; }

    public DateOnly? AmFrom { get; set; }

    public DateOnly? AmTo { get; set; }

    [ForeignKey("AmAdId")]
    [InverseProperty("AssetMasters")]

    // Navigation properties
    [JsonIgnore]
    public virtual AssetDefinition? AmAd { get; set; } = null!;

    [JsonIgnore]
    [ForeignKey("AmAtypeId")]
    [InverseProperty("AssetMasters")]
    public virtual AssetType? AmAtype { get; set; } = null!;

    [JsonIgnore]
    [ForeignKey("AmMakeId")]
    [InverseProperty("AssetMasters")]
    public virtual Vendor? AmMake { get; set; } = null!;
}
