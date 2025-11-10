namespace UI.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint EnrollYear { get; set; }

        public override string ToString() =>
            $"Группа {Name}, {EnrollYear} год поступления";
    }
}