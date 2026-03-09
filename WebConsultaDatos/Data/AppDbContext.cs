using Microsoft.EntityFrameworkCore;
using WebConsultaDatos.Data;

namespace WebConsultaDatos.Data
{
    public class AppDbContext : DbContext
    {
        // Tablas que Entity Framework gestionará
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<CaracteristicasDePiezas> RegistroDePiezas { get; set; }
        public DbSet<HistoricoTrabajo> HistoricoDelTrabajo { get; set; }
        public DbSet<SesionTrabajo> SesionesDeTrabajo { get; set; }
        public DbSet<Aviso> Avisos { get; set; } // Añadimos la tabla nueva

        public AppDbContext()
        {
            this.Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Conexión a tu archivo SQLite
            options.UseSqlite("Data Source=C:\\pruebas\\BDPiezas.s3db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mantenemos tus mapeos originales que sabemos que funcionan
            modelBuilder.Entity<CaracteristicasDePiezas>().ToTable("RegistroDePiezas");
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<HistoricoTrabajo>().ToTable("HistóricoDelTrabajo"); // Con tu tilde original
            modelBuilder.Entity<SesionTrabajo>().ToTable("SesionesDeTrabajo");

            // Añadimos el mapeo de Avisos
            modelBuilder.Entity<Aviso>().ToTable("Avisos");
        }
    }
}