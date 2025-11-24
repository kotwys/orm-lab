using Common;
using Common.Commands;
using Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Features.Persons;

public class PeopleFeature : IFeatureCommandProvider
{
    private readonly MarkSheetContext _context;

    public PeopleFeature(MarkSheetContext context)
    {
        _context = context;
    }

    public IEnumerable<CommandDefinition> GetCommands()
    {
        yield return new CommandDefinition(
            Name: "people",
            Description: "вывести список работников и студентов",
            Execute: PrintPeople
        );
    }

    private void PrintPeople()
    {
        foreach (var person in _context.People.OrderBy(p => p.FamilyName).ToList())
        {
            Console.WriteLine(FormatPerson(person));
        }
    }

    private string FormatPerson(Person person) =>
        person switch
        {
            Student student => FormatStudent(student),
            UniversityStaff staff => FormatStaff(staff),
            _ => throw new ArgumentException("Invalid person type"),
        };

    private string FormatStudent(Student student)
    {
        _context.Entry(student).Navigation(nameof(Student.Group)).Load();
        return $"{student.FamilyName.ToUpper()} {student.GivenName}, студент гр. {student.Group.Name}, поступил(а) в {student.Group.EnrollYear} г.";
    }

    private string FormatStaff(UniversityStaff staff)
    {
        _context.Entry(staff).Navigation(nameof(UniversityStaff.Position)).Load();
        return $"{staff.FamilyName.ToUpper()} {staff.GivenName}, {staff.Position.Name.ToLower()}";
    }
}
