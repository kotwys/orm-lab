namespace UI.Entities
{
    public record Person(
        int Id,
        string FamilyName,
        string GivenName)
    {
        public override string ToString() =>
            $"{FamilyName.ToUpper()} {GivenName}";
    }
}
