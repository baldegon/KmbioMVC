using KmbioMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace KmbioMVC.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<MetodoDePago> MetodosDePago => Set<MetodoDePago>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Capital> Capitales => Set<Capital>();
        public DbSet<Gasto> Gastos => Set<Gasto>();
        public DbSet<GastoRecurrente> GastosRecurrentes => Set<GastoRecurrente>();
        public DbSet<Recomendacion> Recomendaciones => Set<Recomendacion>();
        public DbSet<Auditoria> Auditorias => Set<Auditoria>();
        public DbSet<Convertibilidad> Convertibilidades => Set<Convertibilidad>();
        public DbSet<Merchant> Merchants => Set<Merchant>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Data Seed para probar la APP

            

            // FIN DE DATA SEED PARA PROBAR LA APP
            // -----------------------------------------------------
            // estos son los metodos para crear indices y relaciones dentro de la db
            /*
            // JSON validation
            modelBuilder.Entity<Auditoria>(t =>
            {
                t.ToTable(tb =>
                {
                    tb.HasCheckConstraint("CHK_Auditoria_Meta_JSON", "ISJSON([Meta]) = 1 OR [Meta] IS NULL");
                });
            });
            
             * 
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Username).IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Gasto>()
                .HasOne(g => g.Usuario)
                .WithMany(u => u.Gastos)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Gasto>()
                .HasOne(g => g.Categoria)
                .WithMany(c => c.Gastos)
                .HasForeignKey(g => g.CategoriaId)
                .OnDelete(DeleteBehavior.SetNull);
            */
        }
    }
}
