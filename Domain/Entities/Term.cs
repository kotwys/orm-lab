namespace Domain.Entities
{
    public record Term(
        DateTime StartDate,
        DateTime EndDate,
        string Name
    );
}