using Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Usuarios { get; set; }
        public DbSet<Socio> Socios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<UserRole> UsuariosRoles { get; set; }
        public DbSet<Membresia> Membresias { get; set; }
        public DbSet<MembresiaPlan> Planes { get; set; }
        public DbSet<Pagos> Pagos { get; set; }
        public DbSet<Notificaciones> Notificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================================================
            // 1️⃣ RELACIÓN 1:1 Usuario ↔ Socio
            // ============================================================
            modelBuilder.Entity<User>()
                .HasOne(u => u.Socio)
                .WithOne(s => s.Usuario)
                .HasForeignKey<Socio>(s => s.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // 2️⃣ RELACIÓN N:N Usuario ↔ Rol (UserRole)
            // ============================================================
            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.Roles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // 3️⃣ RELACIÓN 1:N Usuario ↔ Membresias
            // ============================================================
            modelBuilder.Entity<Membresia>()
                .HasOne(m => m.Usuario)
                .WithMany(u => u.Membresias)
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // 4️⃣ RELACIÓN 1:N Membresia ↔ Pagos
            // ============================================================
            modelBuilder.Entity<Membresia>()
                .HasMany(m => m.Pagos)
                .WithOne(p => p.Membresia)
                .HasForeignKey(p => p.MembresiaId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // 5️⃣ RELACIÓN 1:N Usuario ↔ Pagos (⚠️ AQUÍ ESTABA EL PROBLEMA)
            // ============================================================
            // Evitamos eliminación en cascada para romper el ciclo
            modelBuilder.Entity<Pagos>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Pagos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // ============================================================
            // 6️⃣ RELACIÓN 1:N Usuario ↔ Notificaciones
            // ============================================================
            modelBuilder.Entity<Notificaciones>()
                .HasOne(n => n.Usuario)
                .WithMany(u => u.Notificaciones)
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // ============================================================
            // 7️⃣ CONFIGURAR PRECISIÓN DE DECIMALES (evita warnings)
            // ============================================================
            modelBuilder.Entity<MembresiaPlan>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Pagos>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            // ============================================================
            // 8️⃣ ÍNDICES ÚNICOS
            // ============================================================
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Telefono)
                .IsUnique();
        }
    }
}
