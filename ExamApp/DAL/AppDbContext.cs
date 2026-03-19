using ExamApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamApp.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>()
                .Property(x => x.Deadline)
                .HasColumnType("timestamp without time zone");
        }
    }
}
