using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InventarisWeb.Models;

public partial class InventarisContext : DbContext
{
    public InventarisContext()
    {
    }

    public InventarisContext(DbContextOptions<InventarisContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Barang> Barangs { get; set; }

    public virtual DbSet<BarangKeluar> BarangKeluars { get; set; }

    public virtual DbSet<BarangMasuk> BarangMasuks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=DB_Inventaris_PKL;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Barang>(entity =>
        {
            entity.HasKey(e => e.IdBarang).HasName("PK__Barang__A324125EDDA0062E");

            entity.ToTable("Barang");

            entity.Property(e => e.Kategori)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NamaBarang)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TanggalInput)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<BarangKeluar>(entity =>
        {
            entity.HasKey(e => e.IdKeluar).HasName("PK__BarangKe__511ECB10F340EFF8");

            entity.ToTable("BarangKeluar");

            entity.Property(e => e.Tanggal)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdBarangNavigation).WithMany(p => p.BarangKeluars)
                .HasForeignKey(d => d.IdBarang)
                .HasConstraintName("FK__BarangKel__IdBar__5812160E");
        });

        modelBuilder.Entity<BarangMasuk>(entity =>
        {
            entity.HasKey(e => e.IdMasuk).HasName("PK__BarangMa__43B4C43A89BED065");

            entity.ToTable("BarangMasuk");

            entity.Property(e => e.Tanggal)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdBarangNavigation).WithMany(p => p.BarangMasuks)
                .HasForeignKey(d => d.IdBarang)
                .HasConstraintName("FK__BarangMas__IdBar__534D60F1");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0733393402");

            entity.HasIndex(e => e.Username, "UQ__Users__536C85E415B43023").IsUnique();

            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
