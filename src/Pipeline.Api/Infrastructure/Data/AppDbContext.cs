using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Pipeline.Domain.Entities;
using Pipeline.Domain.Enums;

namespace Pipeline.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ContaSocial> ContasSociais => Set<ContaSocial>();
    public DbSet<CanalMonitorado> CanaisMonitorados => Set<CanalMonitorado>();
    public DbSet<VideoFonte> VideosFonte => Set<VideoFonte>();
    public DbSet<CorteVideo> CortesVideo => Set<CorteVideo>();
    public DbSet<Publicacao> Publicacoes => Set<Publicacao>();
    public DbSet<LayoutConfig> LayoutsConfig => Set<LayoutConfig>();
    public DbSet<CapaConfig> CapasConfig => Set<CapaConfig>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Soft delete global filters
        modelBuilder.Entity<Usuario>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<ContaSocial>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<CanalMonitorado>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<VideoFonte>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<CorteVideo>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<Publicacao>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<LayoutConfig>().HasQueryFilter(e => e.DeletadoEm == null);
        modelBuilder.Entity<CapaConfig>().HasQueryFilter(e => e.DeletadoEm == null);

        // Índices
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<ContaSocial>()
            .HasIndex(c => new { c.UsuarioId, c.Plataforma })
            .IsUnique();

        modelBuilder.Entity<LayoutConfig>()
            .HasIndex(l => l.UsuarioId);

        modelBuilder.Entity<CapaConfig>()
            .HasIndex(c => c.UsuarioId);

        // PlataformasDestino como string CSV
        var plataformasComparer = new ValueComparer<List<Plataforma>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            v => v.Aggregate(0, (h, p) => HashCode.Combine(h, p.GetHashCode())),
            v => v.ToList());

        modelBuilder.Entity<CanalMonitorado>()
            .Property(c => c.PlataformasDestino)
            .HasConversion(
                v => string.Join(',', v.Select(p => (int)p)),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                       .Select(s => (Plataforma)int.Parse(s))
                       .ToList())
            .Metadata.SetValueComparer(plataformasComparer);

        // Relacionamentos LayoutConfig
        modelBuilder.Entity<LayoutConfig>()
            .HasOne(l => l.Usuario)
            .WithMany()
            .HasForeignKey(l => l.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacionamentos CapaConfig
        modelBuilder.Entity<CapaConfig>()
            .HasOne(c => c.Usuario)
            .WithMany()
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
