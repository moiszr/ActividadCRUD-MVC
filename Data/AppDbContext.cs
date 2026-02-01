using Microsoft.EntityFrameworkCore;
using ActividadCRUD.Models;

namespace ActividadCRUD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Tarea> Tareas { get; set; }
    }
}