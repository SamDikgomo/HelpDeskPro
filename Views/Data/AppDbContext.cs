using Microsoft.EntityFrameworkCore;
using HelpDeskPro.Models;

namespace HelpDeskPro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; }
    }
}