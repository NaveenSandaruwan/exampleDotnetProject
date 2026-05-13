using Microsoft.EntityFrameworkCore;
using MyAPI.Models;

namespace MyAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Student entity
        modelBuilder.Entity<Student>()
            .HasKey(s => s.Id);

        modelBuilder.Entity<Student>()
            .Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Configure Teacher entity
        modelBuilder.Entity<Teacher>()
            .HasKey(t => t.Id);

        modelBuilder.Entity<Teacher>()
            .Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Seed initial data
        modelBuilder.Entity<Student>().HasData(
            new { Id = 1, Name = "Naveen", Age = 25 },
            new { Id = 2, Name = "John", Age = 22 },
            new { Id = 3, Name = "Alice", Age = 24 }
        );

        modelBuilder.Entity<Teacher>().HasData(
            new { Id = 1, Name = "Sandaruwan", Age = 35 },
            new { Id = 2, Name = "John", Age = 40 },
            new { Id = 3, Name = "Alice", Age = 38 }
        );
    }
}