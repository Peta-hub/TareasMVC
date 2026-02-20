using Microsoft.EntityFrameworkCore;
namespace TareasMVC;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions options) : base(options)
    {
        
    }

    protected ApplicationDBContext()
    {
    }
}
