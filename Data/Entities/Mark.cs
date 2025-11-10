using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities
{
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

        public Domain.Entities.Mark ToDomain() =>
            new(StudentId, CourseId, Date, Value, ReadOnly);
    }
}
