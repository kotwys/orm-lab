namespace UI.Entities
{
    public record Term(
        DateTime StartDate,
        DateTime EndDate,
        string Name)
    {
        public override string ToString() =>
            $"{Name} ({StartDate:dd.MM.yyyy}–{EndDate:dd.MM.yyyy})";
    }
}
