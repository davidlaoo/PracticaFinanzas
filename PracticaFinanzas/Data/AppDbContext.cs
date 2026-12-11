using Bogus;
using Microsoft.EntityFrameworkCore;
using PracticaFinanzas.MVVM.Models;
using SQLITEDemo;
using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaFinanzas.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TransaccionModel> Customers => Set<TransaccionModel>();
        public DbSet<TransaccionModel> Transacciones { get; set; }

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
             : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite(Constants.ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Customer
            modelBuilder.Entity<TransaccionModel>(entity =>
            {
                entity.ToTable("Transacciones");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nombre).IsRequired();
                entity.Property(c => c.Cantidad);
                entity.Property(c => c.Fecha);
                entity.Property(c => c.EsIngreso);
            });
        }

        /// <summary>
        /// Crea automáticamente la base de datos SQLite local y todas sus tablas si aún no existen.
        /// </summary>
        public void InitializeDatabase()
        {
            //Database.EnsureDeleted(); // solo debug
            Database.EnsureCreated();

            //// Only seed if the table has no records yet
            //if (!Transacciones.Any())
            //{
            //    // Optional: Use a fixed seed so it generates the exact same fake data every time
            //    Randomizer.Seed = new Random(12345);

            //    // Configure Bogus with Spanish ("es") locale
            //    var transaccionFaker = new Faker<TransaccionModel>("es")
            //        .RuleFor(t => t.Nombre, f => f.Commerce.ProductName())
            //        .RuleFor(t => t.Cantidad, f => f.Random.Float(-5, 5))
            //        .RuleFor(t => t.EsIngreso, f => f.Random.Bool())
            //        .RuleFor(t => t.Fecha, f => f.Date.Soon(1));

            //    // Generate 15 fake transactions
            //    var datosFalsos = transaccionFaker.Generate(2);

            //    Transacciones.AddRange(datosFalsos);
            //    SaveChanges();
            //}
        }
    }
}
