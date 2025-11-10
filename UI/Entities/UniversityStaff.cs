namespace UI.Entities
{
    public class UniversityStaff
    {
        public int Id { get; set; }
        public string FamilyName { get; set; } = null!;
        public string GivenName { get; set; } = null!;
        public int PositionId { get; set; }
        public string PositionName { get; set; } = null!;

        public override string ToString() =>
            $"{FamilyName.ToUpper()} {GivenName}, {PositionName.ToLower()}";
    }
}