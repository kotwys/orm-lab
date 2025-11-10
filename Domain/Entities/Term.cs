namespace Domain.Entities
{
    public record Term(
        DateTime StartDate,
        DateTime EndDate,
        string Name)
    {
        public bool Contains(DateTime instant) =>
            instant >= StartDate && instant < EndDate;
    };
}
