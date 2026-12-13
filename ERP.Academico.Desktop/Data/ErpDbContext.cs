
using System;
using System.IO;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Data
{
    public class ErpDbContext : DbContext
    {
        public DbSet<Producto> Productos => Set<Producto>();

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        public DbSet<Venta> Ventas => Set<Venta>();

        public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

        public DbSet<Cliente> Clientes => Set<Cliente>();

        public DbSet<Proveedor> Proveedores => Set<Proveedor>();
        
        public DbSet<Compra> Compras => Set<Compra>();

        public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            string carpeta = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "ERP-Academico-UAS");

            Directory.CreateDirectory(carpeta);

            string ruta = Path.Combine(
                carpeta, "erp_academico.db");

            optionsBuilder.UseSqlite($"Data Source={ruta}");
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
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

            modelBuilder.Entity<Usuario>(entidad =>
            {
                entidad.ToTable("Usuarios");

                entidad.HasKey(u => u.Id);

                entidad.Property(u => u.Nombre)
                    .IsRequired()
                    .HasMaxLength(120);

                entidad.Property(u => u.NombreUsuario)
                    .IsRequired()
                    .HasMaxLength(50);

                entidad.HasIndex(u => u.NombreUsuario)
                    .IsUnique();

                entidad.Property(u => u.ContrasenaHash)
                    .IsRequired();

                entidad.Property(u => u.ContrasenaSalt)
                    .IsRequired();

                entidad.Property(u => u.Rol)
                    .IsRequired()
                    .HasMaxLength(30);
            });

            modelBuilder.Entity<Venta>(entidad =>
            {
                entidad.ToTable("Ventas");

                entidad.HasKey(v => v.Id);

                entidad.Property(v => v.Fecha)
                    .IsRequired();

                entidad.Property(v => v.NombreCliente)
                    .IsRequired()
                    .HasMaxLength(150);

                entidad.Property(v => v.Total)
                    .HasConversion<double>();

                entidad.HasOne(v => v.Cliente)
                    .WithMany()
                    .HasForeignKey(v => v.ClienteId)
                    .OnDelete(DeleteBehavior.SetNull);

                entidad.HasMany(v => v.Detalles)
                    .WithOne(d => d.Venta)
                    .HasForeignKey(d => d.VentaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DetalleVenta>(entidad =>
            {
                entidad.ToTable("DetallesVenta");

                entidad.HasKey(d => d.Id);

                entidad.Property(d => d.NombreProducto)
                    .IsRequired()
                    .HasMaxLength(150);

                entidad.Property(d => d.PrecioUnitario)
                    .HasConversion<double>();

                entidad.Property(d => d.Subtotal)
                    .HasConversion<double>();

                entidad.HasIndex(d => d.VentaId);

                entidad.HasIndex(d => d.ProductoId);
            });

            modelBuilder.Entity<Compra>(entidad =>
            {
                entidad.ToTable("Compras");

                entidad.HasKey(c => c.Id);

                entidad.Property(c => c.Total)
                    .HasConversion<double>();

                entidad.HasOne(c => c.Proveedor)
                    .WithMany()
                    .HasForeignKey(c => c.ProveedorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entidad.HasMany(c => c.Detalles)
                    .WithOne(d => d.Compra)
                    .HasForeignKey(d => d.CompraId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DetalleCompra>(entidad =>
            {
                entidad.ToTable("DetallesCompra");

                entidad.HasKey(d => d.Id);

                entidad.Property(d => d.NombreProducto)
                    .IsRequired()
                    .HasMaxLength(150);

                entidad.Property(d => d.PrecioUnitario)
                    .HasConversion<double>();

                entidad.Property(d => d.Subtotal)
                    .HasConversion<double>();

                entidad.HasIndex(d => d.CompraId);

                entidad.HasIndex(d => d.ProductoId);
            });

            modelBuilder.Entity<Cliente>(entidad =>
            {
                entidad.ToTable("Clientes");
                entidad.HasKey(c => c.Id);
                entidad.Property(c => c.Nombre).IsRequired().HasMaxLength(120);
                entidad.Property(c => c.Telefono).HasMaxLength(20);
                entidad.Property(c => c.Correo).HasMaxLength(120);
                entidad.Property(c => c.Direccion).HasMaxLength(200);
            });

        }
    }
}

