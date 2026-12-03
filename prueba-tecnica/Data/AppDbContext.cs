
using Microsoft.EntityFrameworkCore;

namespace prueba_tecnica.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
