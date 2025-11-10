namespace Data.Entities
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string FamilyName { get; set; } = null!;
        public string GivenName { get; set; } = null!;
    }
}