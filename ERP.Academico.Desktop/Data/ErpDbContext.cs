
using System;
using System.IO;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Data
{
    public class ErpDbContext : DbContext
    {
        public DbSet<Producto> Productos => Set<Producto>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ERP-Academico-UAS");

            Directory.CreateDirectory(carpeta);

            string rutaBaseDatos = Path.Combine(
                carpeta, "erp_academico.db");

            optionsBuilder.UseSqlite($"Data Source={rutaBaseDatos}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>(entidad =>
            {
                entidad.HasKey(p => p.Id);

                entidad.Property(p => p.Codigo)
                    .IsRequired()
                    .HasMaxLength(30);

                entidad.HasIndex(p => p.Codigo)
                    .IsUnique();

                entidad.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(150);

                entidad.Property(p => p.Categoria)
                    .IsRequired()
                    .HasMaxLength(80);

                entidad.Property(p => p.Precio)
                    .HasConversion<double>();
            });
        }
    }
}
