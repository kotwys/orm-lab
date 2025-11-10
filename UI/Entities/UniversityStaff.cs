namespace UI.Entities
{
    public record UniversityStaff(
        int Id,
        string FamilyName,
        string GivenName,
        int PositionId,
        string PositionName
    ) : Person(Id, FamilyName, GivenName)
    {
        public override string ToString() =>
            $"{base.ToString()}, {PositionName.ToLower()}";
    }
}
