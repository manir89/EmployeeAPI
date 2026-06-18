 
using aspnetcore.Models;
using Microsoft.EntityFrameworkCore;

namespace aspnetcore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
            base(options)
        {
        }

        public DbSet<ClientUser> ClientUsers => Set<ClientUser>();
    }
}
