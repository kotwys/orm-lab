namespace UI.Entities
{
    public class Mark
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public uint Value { get; set; }
        public bool ReadOnly { get; set; }

        public override string ToString()
        {
            var icon = ReadOnly ? " 🔒" : "";
            return $"{Date:dd.MM.yyyy}: {Value}{icon}";
        }
    }
}