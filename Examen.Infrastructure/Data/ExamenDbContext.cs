using Examen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Data;

public class ExamenDbContext : DbContext
{
    public ExamenDbContext(DbContextOptions<ExamenDbContext> options) : base(options)
    {
    }

    public DbSet<ExamenEntity> Examenes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExamenEntity>(entity =>
        {
            entity.ToTable("tblExamen");
            entity.HasKey(e => e.IdExamen);
            entity.Property(e => e.IdExamen).HasColumnName("idExamen").ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre).HasColumnName("Nombre").IsRequired().HasMaxLength(200);
            entity.Property(e => e.Descripcion).HasColumnName("Descripcion").HasMaxLength(500);
        });
    }
}
