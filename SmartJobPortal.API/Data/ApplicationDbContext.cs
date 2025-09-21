using Microsoft.EntityFrameworkCore;
using SmartJobPortal.API.Models;

namespace SmartJobPortal.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<JobPost> JobPosts { get; set; }
    }
}
