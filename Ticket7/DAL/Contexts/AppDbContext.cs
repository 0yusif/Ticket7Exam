using Microsoft.EntityFrameworkCore;
using Ticket7.Models;



namespace Ticket7.DAL.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Collection> Collections { get; set; }
    }
}
