using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AssetManagemetMT6.Models;

public partial class AssetManagementContext : DbContext
{
    public AssetManagementContext()
    {
    }

    public AssetManagementContext(DbContextOptions<AssetManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssetDefinition> AssetDefinitions { get; set; }

    public virtual DbSet<AssetMaster> AssetMasters { get; set; }

    public virtual DbSet<AssetType> AssetTypes { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public virtual DbSet<UserRegistration> UserRegistrations { get; set; }

    public virtual DbSet<Vendor> Vendors { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=ARJUN-PC\\SQLEXPRESS;Initial Catalog=AssetManagement;Integrated Security=True;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetDefinition>(entity =>
        {
            entity.HasKey(e => e.AdId).HasName("PK__AssetDef__7130D5AE0DD13AB6");

            entity.HasOne(d => d.AdType).WithMany(p => p.AssetDefinitions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AssetDefi__AdTyp__440B1D61");
        });

        modelBuilder.Entity<AssetMaster>(entity =>
        {
            entity.HasKey(e => e.AmId).HasName("PK__AssetMas__7B70291AAF48D6D8");

            entity.HasOne(d => d.AmAd).WithMany(p => p.AssetMasters)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AssetMast__AmAdI__4D94879B");

            entity.HasOne(d => d.AmAtype).WithMany(p => p.AssetMasters)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AssetMast__AmAty__4BAC3F29");

            entity.HasOne(d => d.AmMake).WithMany(p => p.AssetMasters)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AssetMast__AmMak__4CA06362");
        });

        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasKey(e => e.AtId).HasName("PK__AssetTyp__053114B719CC0709");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Login__3214EC07FC861AA6");
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PdId).HasName("PK__Purchase__A0023E7C0D819EE8");

            entity.HasOne(d => d.PdAd).WithMany(p => p.PurchaseOrders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__PdAdI__5070F446");

            entity.HasOne(d => d.PdType).WithMany(p => p.PurchaseOrders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__PdTyp__5165187F");

            entity.HasOne(d => d.PdVendor).WithMany(p => p.PurchaseOrders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PurchaseO__PdVen__52593CB8");
        });

        modelBuilder.Entity<UserRegistration>(entity =>
        {
            entity.HasKey(e => e.Uid).HasName("PK__UserRegi__C5B196629C53D483");

            entity.HasOne(d => d.Login).WithMany(p => p.UserRegistrations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserRegis__Login__3A81B327");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasKey(e => e.VdId).HasName("PK__Vendor__B71EEA70CA33BC3D");

            entity.HasOne(d => d.VdAtype).WithMany(p => p.Vendors).HasConstraintName("FK__Vendor__VdAtypeI__46E78A0C");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
