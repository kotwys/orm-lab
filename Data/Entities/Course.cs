namespace Data.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint Credits { get; set; }

        public ICollection<Mark> Marks { get; } = new List<Mark>();

        public Domain.Entities.Course ToDomain() =>
            new(Id, Name, Credits);
    }
}
