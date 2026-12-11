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

            modelBuilder.Entity<TransaccionModel>(entity =>
            {
                entity.ToTable("Transacciones");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Identificador);
                entity.Property(c => c.Nombre);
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
            //Database.EnsureDeleted(); // solo debug para resetear programaticamente el archivo sqlite
            Database.EnsureCreated();
        }
    }
}
