namespace Data.Entities
{
    public class Student : Person
    {
        public int GroupId { get; set; }

        public Group Group { get; set; } = null!;
        public ICollection<Mark> Marks { get; } = null!;

        public Domain.Entities.Student ToDomain() =>
            new(Id, FamilyName, GivenName, GroupId, Group.Name, Group.EnrollYear);
    }
}
