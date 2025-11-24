using Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Common;

public class MarkSheetContext : DbContext
{
    public DbSet<Person> People { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<UniversityStaff> UniversityStaff { get; set; } = null!;

    public DbSet<Position> Positions { get; set; } = null!;
    public DbSet<Group> Groups { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Term> Terms { get; set; } = null!;
    public DbSet<Mark> Marks { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite("Data Source=../data.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Position>()
            .HasData(
                new Position { Id = -1, Name = "Профессор" },
                new Position { Id = -2, Name = "Доцент" },
                new Position { Id = -3, Name = "Ассистент" }
            );
    }
}
