namespace UI.Entities
{
    public record Student(
        int Id,
        string FamilyName,
        string GivenName,
        int GroupId,
        string GroupName,
        uint EnrollYear
    ) : Person(Id, FamilyName, GivenName)
    {
        public override string ToString() =>
            $"{base.ToString()}, студент гр. {GroupName}, поступил(а) в {EnrollYear} г.";

        public string ShowInGroup() => $"<{Id}> {base.ToString()}";
    }
}
