using Microsoft.EntityFrameworkCore;
using REST_API_Example.Model;

namespace REST_API_Example.Data
{
    //public class ApplicationDbContext
    //{
    //}

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
