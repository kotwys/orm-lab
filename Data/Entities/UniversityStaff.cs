namespace Data.Entities
{
    public class UniversityStaff : Person
    {
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;

        public Domain.Entities.UniversityStaff ToDomain() =>
            new(Id, FamilyName, GivenName, PositionId, Position.Name);
    }
}
