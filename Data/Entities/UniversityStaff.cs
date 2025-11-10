namespace Data.Entities
{
    public class UniversityStaff : Person
    {
        public int PositionId { get; set; }
        public Position Position { get; set; } = null!;
    }
}