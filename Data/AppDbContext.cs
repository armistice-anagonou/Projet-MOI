using Microsoft.EntityFrameworkCore;
using Moi.Models;

namespace Moi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<MessageContact> Messages => Set<MessageContact>();
}