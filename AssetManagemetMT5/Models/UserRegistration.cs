using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

[Table("UserRegistration")]
public partial class UserRegistration
{
    [Key]
    [Column("UId")]
    public int Uid { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string LastName { get; set; } = null!;

    public int? Age { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    public int LoginId { get; set; }

    [ForeignKey("LoginId")]
    [InverseProperty("UserRegistrations")]
    public virtual Login Login { get; set; } = null!;
}
