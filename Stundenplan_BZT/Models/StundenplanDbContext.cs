using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Stundenplan_BZT.Models;

public partial class StundenplanDbContext : DbContext
{
    public StundenplanDbContext()
    {
    }

    public StundenplanDbContext(DbContextOptions<StundenplanDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Klasse> Klasses { get; set; }

    public virtual DbSet<Lehrer> Lehrers { get; set; }

    public virtual DbSet<Schulzimmer> Schulzimmers { get; set; }

    public virtual DbSet<StundenplanEintrag> StundenplanEintrags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=StundenplanDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Klasse>(entity =>
        {
            entity.ToTable("Klasse");

            entity.HasIndex(e => e.KlassenCode, "UQ_Klasse_Code").IsUnique();

            entity.Property(e => e.KlasseId).HasColumnName("KlasseID");
            entity.Property(e => e.KlassenCode).HasMaxLength(20);
        });

        modelBuilder.Entity<Lehrer>(entity =>
        {
            entity.ToTable("Lehrer");

            entity.Property(e => e.LehrerId).HasColumnName("LehrerID");
            entity.Property(e => e.Name).HasMaxLength(80);
        });

        modelBuilder.Entity<Schulzimmer>(entity =>
        {
            entity.ToTable("Schulzimmer");

            entity.HasIndex(e => e.ZimmerCode, "UQ_Schulzimmer_Code").IsUnique();

            entity.Property(e => e.SchulzimmerId).HasColumnName("SchulzimmerID");
            entity.Property(e => e.ZimmerCode).HasMaxLength(20);
        });

        modelBuilder.Entity<StundenplanEintrag>(entity =>
        {
            entity.HasKey(e => e.EintragId);

            entity.ToTable("StundenplanEintrag");

            entity.HasIndex(e => new { e.KlasseId, e.Datum, e.UhrzeitVon }, "IX_Eintrag_Klasse_Datum");

            entity.HasIndex(e => new { e.LehrerId, e.Datum, e.UhrzeitVon }, "IX_Eintrag_Lehrer_Datum");

            entity.HasIndex(e => new { e.SchulzimmerId, e.Datum, e.UhrzeitVon }, "IX_Eintrag_Zimmer_Datum");

            entity.Property(e => e.EintragId).HasColumnName("EintragID");
            entity.Property(e => e.ErfasstAm)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_StundenplanEintrag_ErfasstAm");
            entity.Property(e => e.KlasseId).HasColumnName("KlasseID");
            entity.Property(e => e.LehrerId).HasColumnName("LehrerID");
            entity.Property(e => e.SchulzimmerId).HasColumnName("SchulzimmerID");
            entity.Property(e => e.UhrzeitBis).HasPrecision(0);
            entity.Property(e => e.UhrzeitVon).HasPrecision(0);

            entity.HasOne(d => d.Klasse).WithMany(p => p.StundenplanEintrags)
                .HasForeignKey(d => d.KlasseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StundenplanEintrag_Klasse");

            entity.HasOne(d => d.Lehrer).WithMany(p => p.StundenplanEintrags)
                .HasForeignKey(d => d.LehrerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StundenplanEintrag_Lehrer");

            entity.HasOne(d => d.Schulzimmer).WithMany(p => p.StundenplanEintrags)
                .HasForeignKey(d => d.SchulzimmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StundenplanEintrag_Schulzimmer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
