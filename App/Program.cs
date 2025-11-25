using Common;
using Common.Commands;
using Features.Courses;
using Features.Groups;
using Features.Marks;
using Features.Persons;
using Features.Terms;

public class Program
{
    public static void Main()
    {
        using var context = new MarkSheetContext();

        var features = new IFeatureCommandProvider[]
        {
            new PeopleFeature(context),
            new GroupsFeature(context),
            new CoursesFeature(context),
            new TermsFeature(context),
            new MarksFeature(context),
        };

        var commands = features
            .SelectMany(feature => feature.GetCommands())
            .ToList();
        var commandMap = commands.ToDictionary(
            command => command.Name,
            command => command,
            StringComparer.OrdinalIgnoreCase
        );

        Console.WriteLine(BuildWelcome(commands));

        try
        {
            for (;;)
            {
                Console.Write("-> ");
                var input = Console.ReadLine();
                if (input == null)
                    throw new InputEndedException();

                var commandName = input.Trim();
                if (commandName.Length == 0)
                {
                    continue;
                }

                if (commandMap.TryGetValue(commandName, out var command))
                {
                    command.Execute();
                }
                else
                {
                    Console.WriteLine($"Неизвестная команда: {commandName}");
                }
            }
        }
        catch (InputEndedException)
        {
        }
        finally
        {
            context.SaveChanges();
            Console.WriteLine();
        }
    }

    private static string BuildWelcome(IEnumerable<CommandDefinition> commands)
    {
        var lines = new List<string> { "Доступные команды:" };
        foreach (var command in commands)
        {
            lines.Add($"  {command.Name,-8}- {command.Description}");
        }
        lines.Add("\nДля выхода нажмите Ctrl-D.");
        return string.Join("\n", lines);
    }
}
