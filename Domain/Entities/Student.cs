namespace Domain.Entities
{
    public record Student(
        int Id,
        string FamilyName,
        string GivenName,
        int GroupId,
        string GroupName,
        uint EnrollYear
    ) : Person(Id, FamilyName, GivenName);
}
