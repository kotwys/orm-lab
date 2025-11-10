using Microsoft.EntityFrameworkCore;
using Data.Entities;

namespace Data
{
    public class MarkSheetContext : DbContext
    {
        public DbSet<Person> People { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<UniversityStaff> UniversityStaff { get; set; }

        public DbSet<Position> Positions { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Mark> Marks { get; set; }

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
}