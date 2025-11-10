namespace UI.Entities
{
    public record Course(
        int Id,
        string Name,
        uint Credits)
    {
        public override string ToString() =>
            $"<{Id}> {Name} ({Credits} з.е.)";
    }
}
