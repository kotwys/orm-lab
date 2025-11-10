namespace UI.Entities
{
    public class Term
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Name { get; set; } = null!;

        public override string ToString() =>
            $"{Name} ({StartDate:dd.MM.yyyy}–{EndDate:dd.MM.yyyy})";
    }
}