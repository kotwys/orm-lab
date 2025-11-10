namespace UI.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FamilyName { get; set; } = null!;
        public string GivenName { get; set; } = null!;
        public int GroupId { get; set; }
        public string GroupName { get; set; } = null!;
        public uint EnrollYear { get; set; }

        public override string ToString() =>
            $"{FamilyName.ToUpper()} {GivenName}, студент гр. {GroupName}, поступил(а) в {EnrollYear} г.";
    }
}