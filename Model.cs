using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Model
{
    public class MarkSheetContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Term> Terms { get; set; }
        public DbSet<Mark> Marks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=../data.db");
        }
    }

    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint EnrollYear { get; set; }

        public ICollection<Student> Students { get; } = new List<Student>();
    }

    public class Student
    {
        public int Id { get; set; }
        public string FamilyName { get; set; } = null!;
        public string GivenName { get; set; } = null!;
        public int GroupId { get; set; }

        public Group Group { get; set; } = null!;
        public ICollection<Mark> Marks { get; } = null!;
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
