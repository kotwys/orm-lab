namespace Domain.Entities
{
    public record UniversityStaff(
        int Id,
        string FamilyName,
        string GivenName,
        int PositionId,
        string PositionName
    ) : Person(Id, FamilyName, GivenName);
}
