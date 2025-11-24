using Common;
using Common.Commands;
using Common.Entities;

namespace Features.Courses;

public class CoursesFeature : IFeatureCommandProvider
{
    private readonly MarkSheetContext _context;

    public CoursesFeature(MarkSheetContext context)
    {
        _context = context;
    }

    public IEnumerable<CommandDefinition> GetCommands()
    {
        yield return new CommandDefinition(
            Name: "courses",
            Description: "просмотреть список дисциплин",
            Execute: PrintCourses
        );
    }

    private void PrintCourses()
    {
        foreach (var course in _context.Courses)
        {
            Console.WriteLine($"  <{course.Id}> {course.Name} ({course.Credits} з.е.)");
        }
    }
}
