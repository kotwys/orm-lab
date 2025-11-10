using System.ComponentModel.DataAnnotations;

namespace Data.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint EnrollYear { get; set; }

        public ICollection<Student> Students { get; } = new List<Student>();

        public Domain.Entities.Group ToDomain() =>
            new(Id, Name, EnrollYear);
    }
}
