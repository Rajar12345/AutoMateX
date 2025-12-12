using Microsoft.EntityFrameworkCore;
using AutomationAPI.Models;

namespace AutomationAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserRequirement> UserRequirements { get; set; }
        public DbSet<ApplicationModule> ApplicationModules { get; set; }
        public DbSet<AutomationTask> AutomationTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<UserRequirement>().HasKey(u => u.Id);
            modelBuilder.Entity<ApplicationModule>().HasKey(a => a.Id);
            modelBuilder.Entity<AutomationTask>().HasKey(a => a.Id);
        }
    }
}
