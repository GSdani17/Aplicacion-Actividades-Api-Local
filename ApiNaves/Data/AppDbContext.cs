using Microsoft.EntityFrameworkCore;
using ApiNaves.Models;

namespace ApiNaves.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuarios> Usuarios { get; set; }
    }
}

