using Inventarios.DAL.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Inventarios.DAL.Data
{
    public class InventarioDbContext : DbContext
    {
        public InventarioDbContext(DbContextOptions<InventarioDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}