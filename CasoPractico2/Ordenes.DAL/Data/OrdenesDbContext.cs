using Microsoft.EntityFrameworkCore;
using Ordenes.DAL.Entidades;

namespace Ordenes.DAL.Data
{
    public class OrdenesDbContext : DbContext
    {
        public OrdenesDbContext(DbContextOptions<OrdenesDbContext> options)
            : base(options)
        {
        }

        public DbSet<Orden> Ordenes { get; set; }

        public DbSet<DetalleOrden> DetallesOrden { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Orden>()
                .HasMany(o => o.Detalles)
                .WithOne(d => d.Orden)
                .HasForeignKey(d => d.OrdenId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
