using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Model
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

    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint EnrollYear { get; set; }

        public ICollection<Student> Students { get; } = new List<Student>();
    }

    public class Position
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public abstract class Person
    {
        public int Id { get; set; }
        public string FamilyName { get; set; } = null!;
        public string GivenName { get; set; } = null!;

        public override string ToString() =>
            $"{FamilyName.ToUpper()} {GivenName}";
    }

    public class Student : Person
    {
        public int GroupId { get; set; }

        public Group Group { get; set; } = null!;
        public ICollection<Mark> Marks { get; } = null!;

        public override string ToString() =>
            $"{base.ToString()}, студент гр. {Group.Name}, поступил(а) в {Group.EnrollYear} г.";
    }

    public class UniversityStaff : Person
    {
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;

        public override string ToString() =>
            $"{base.ToString()}, {Position.Name.ToLower()}";
    }

    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint Credits { get; set; }

        public ICollection<Mark> Marks { get; } = new List<Mark>();
    }

    public class Term
    {
        [Key]
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Name { get; set; } = null!;
    }

    [PrimaryKey(nameof(StudentId), nameof(CourseId), nameof(Date))]
    public class Mark
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public uint Value { get; set; }
        public bool ReadOnly { get; set; }

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}
