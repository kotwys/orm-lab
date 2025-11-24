using Common;
using Common.Commands;
using Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Features.Marks;

public class MarksFeature : IFeatureCommandProvider
{
    private readonly MarkSheetContext _context;

    public MarksFeature(MarkSheetContext context)
    {
        _context = context;
    }

    public IEnumerable<CommandDefinition> GetCommands()
    {
        yield return new CommandDefinition(
            Name: "mark",
            Description: "поставить/убрать/изменить оценку",
            Execute: HandleMark
        );
        yield return new CommandDefinition(
            Name: "sheet",
            Description: "просмотреть журнал оценок",
            Execute: ShowMarkSheet
        );
    }

    private void HandleMark()
    {
        var course = ConsoleHelpers.Ask(
            "ИД курса (? = показать список): ",
            ConsoleHelpers.EntityFinder(_context.Courses, "Курс не найден"),
            PrintCourses
        );
        var student = ConsoleHelpers.Ask(
            "ИД студента (? = показать список): ",
            ConsoleHelpers.EntityFinder(_context.Students, "Студент не найден"),
            PrintGroups
        );
        var dateText = ConsoleHelpers.Ask(
            "Дата: ",
            input => (!string.IsNullOrEmpty(input), input)
        );
        var date = DateTime.Parse(dateText, null).Date;

        var mark = _context.Marks.Find(student.Id, course.Id, date);
        if (mark != null && mark.ReadOnly)
        {
            Console.WriteLine("Оценка защищена от изменений");
        }
        else if (mark != null)
        {
            Console.WriteLine("[Найдена оценка]");
            var answer = ConsoleHelpers.Ask(
                "Новая оценка (оставьте пустым, чтобы удалить): ",
                input =>
                    string.IsNullOrWhiteSpace(input)
                        ? (true, null as uint?)
                        : (uint.TryParse(input, out var v), v)
            );

            if (answer == null)
            {
                _context.Marks.Remove(mark);
                Console.WriteLine("Оценка удалена");
            }
            else
            {
                mark.Value = (uint)answer;
                Console.WriteLine("Оценка изменена");
            }
        }
        else
        {
            var answer = ConsoleHelpers.Ask(
                "Поставить новую оценку: ",
                input => (uint.TryParse(input, out var v), v)
            );
            mark = new Mark
            {
                StudentId = student.Id,
                CourseId = course.Id,
                Date = date,
                Value = answer,
            };
            _context.Marks.Add(mark);
            Console.WriteLine("Оценка добавлена");
        }

        _context.SaveChanges();
    }

    private void ShowMarkSheet()
    {
        var terms = _context.Terms.ToList();
        var marks = _context.Marks
            .Include(m => m.Course)
            .Include(m => m.Student)
            .ThenInclude(s => s.Group)
            .ToList();

        var data =
            from m in marks
            orderby m.Date
            group m by terms.Find(
                term => m.Date >= term.StartDate && m.Date < term.EndDate
            )
            into byterms
            from g4 in (
                from m in byterms
                group m by m.Course into bycourses
                from g2 in (
                    from m in bycourses
                    group m by m.Student into bystudent
                    orderby bystudent.Key.FamilyName
                    group bystudent by bystudent.Key.Group into bygroup
                    orderby bygroup.Key.Id
                    select bygroup
                )
                group g2 by bycourses.Key
            )
            group g4 by byterms.Key;

        foreach (var g5 in data)
        {
            var term = g5.Key;
            Console.WriteLine(term != null ? term.Name : "Неизвестный семестр");
            foreach (var g4 in g5)
            {
                var course = g4.Key;
                Console.WriteLine($"  <{course.Id}> {course.Name}:");
                foreach (var g3 in g4)
                {
                    var group = g3.Key;
                    Console.WriteLine($"    {group.Name}");
                    foreach (var g2 in g3)
                    {
                        var student = g2.Key;
                        Console.WriteLine($"      <{student.Id}> {student.FamilyName.ToUpper()} {student.GivenName}");
                        foreach (var mark in g2)
                        {
                            var icon = mark.ReadOnly ? " 🔒" : "";
                            Console.WriteLine($"        {mark.Date:dd.MM.yyyy}: {mark.Value}{icon}");
                        }
                    }
                }
            }
        }
    }

    private void PrintCourses()
    {
        foreach (var course in _context.Courses)
        {
            Console.WriteLine($"  <{course.Id}> {course.Name} ({course.Credits} з.е.)");
        }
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
