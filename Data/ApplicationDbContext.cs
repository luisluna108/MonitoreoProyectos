using MonitoreoProyectos.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MonitoreoProyectos.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor que usa el connection string del Web.config
        public ApplicationDbContext() : base("DefaultConnection")
        {
            // Crear la base de datos si no existe
            Database.SetInitializer(new CreateDatabaseIfNotExists<ApplicationDbContext>());
        }

        // DbSet para la entidad Proyecto
        public DbSet<Proyecto> Proyectos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales si son necesarias
            modelBuilder.Entity<Proyecto>()
                .HasKey(p => p.Nombre);
        }
    }
}