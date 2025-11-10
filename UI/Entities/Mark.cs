namespace UI.Entities
{
    public record Mark(
        int StudentId,
        int CourseId,
        DateTime Date,
        uint Value,
        bool ReadOnly)
    {
        public override string ToString()
        {
            var icon = ReadOnly ? " 🔒" : "";
            return $"{Date:dd.MM.yyyy}: {Value}{icon}";
        }
    }
}
