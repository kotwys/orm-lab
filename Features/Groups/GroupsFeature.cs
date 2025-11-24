using Common;
using Common.Commands;
using Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Features.Groups;

public class GroupsFeature : IFeatureCommandProvider
{
    private readonly MarkSheetContext _context;

    public GroupsFeature(MarkSheetContext context)
    {
        _context = context;
    }

    public IEnumerable<CommandDefinition> GetCommands()
    {
        yield return new CommandDefinition(
            Name: "groups",
            Description: "просмотреть студенческие группы",
            Execute: PrintGroups
        );
    }

    private void PrintGroups()
    {
        foreach (var group in _context.Groups.Include(g => g.Students))
        {
            Console.WriteLine($"  Группа {group.Name}, {group.EnrollYear} год поступления");
            foreach (var student in group.Students.OrderBy(v => v.FamilyName))
            {
                Console.WriteLine($"    <{student.Id}> {student.FamilyName.ToUpper()} {student.GivenName}");
            }
        }
    }
}
