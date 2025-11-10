namespace UI.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public uint Credits { get; set; }

        public override string ToString() =>
            $"<{Id}> {Name} ({Credits} з.е.)";
    }
}