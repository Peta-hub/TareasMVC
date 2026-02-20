using Microsoft.EntityFrameworkCore;
using TareasMVC.Entidades;
namespace TareasMVC;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions options) : base(options)
    {
        
    }

    public DbSet<Tarea> Tareas { get; set; }
}
