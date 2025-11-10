namespace UI.Entities
{
    public record Group(
        int Id,
        string Name,
        uint EnrollYear)
    {
        public override string ToString() =>
            $"Группа {Name}, {EnrollYear} год поступления";
    }
}
