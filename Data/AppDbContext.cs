using Microsoft.EntityFrameworkCore;

namespace Moi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
}