using GestaoObraCivilBlazor.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoObraCivilBlazor.Data
{
    /// <summary>
    /// The application's database context. Inherits from IdentityDbContext to include identity tables.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for our domain entities
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<BudgetItem> BudgetItems => Set<BudgetItem>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<DailyLog> DailyLogs => Set<DailyLog>();
        public DbSet<DailyPhoto> DailyPhotos => Set<DailyPhoto>();
        public DbSet<Document> Documents => Set<Document>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Additional configuration if needed
            builder.Entity<Project>().Property(p => p.Name).HasMaxLength(200).IsRequired();
            builder.Entity<TaskItem>().Property(t => t.Title).HasMaxLength(200).IsRequired();
            builder.Entity<Document>().Property(d => d.Name).HasMaxLength(200).IsRequired();
        }
    }
}