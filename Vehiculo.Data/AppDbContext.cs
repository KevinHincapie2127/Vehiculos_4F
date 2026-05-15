using Microsoft.EntityFrameworkCore;
using Lib_Vehiculo.Domain.KH.Entities;

namespace Lib_Vehiculo.Data.KH
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehiculos> Vehiculos { get; set; }
        public DbSet<Tipos> Tipos { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
        public DbSet<Persona> Personas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehiculos>()
                .Property(v => v.Marca)
                .IsRequired();
        }
    }
}