using AzureFundamentals.Models;
using Microsoft.EntityFrameworkCore;

namespace MyAzureFun.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
                
        }
        public DbSet<SalesRequest> SalesRequests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<SalesRequest>().ToTable("SalesRequest");
            modelBuilder.Entity<SalesRequest>(entity => entity.HasKey(i => i.Id));
        }
    }
}
