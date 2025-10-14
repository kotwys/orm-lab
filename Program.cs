using Lab2.Model;
using Microsoft.EntityFrameworkCore;

public class EndOfStreamException : Exception
{
    public EndOfStreamException() : base("EOS") { }
}

public class Program
{
    const string WELCOME_STRING =
        "Доступные команды:\n" +
        "  people   - вывести список работников и студентов\n" +
        "  groups   - просмотреть студенческие группы\n" +
        "  courses  - просмотреть список дисциплин\n" +
        "  terms    - показать список семестров\n" +
        "  sheet    - просмотреть журнал оценок\n" +
        "  mark     - поставить/убрать/изменить оценку\n" +
        "\n" +
        "Для выхода нажмите Ctrl-D.\n";
    static MarkSheetContext context = null!;

    public static void Main()
    {
        context = new MarkSheetContext();

        Console.WriteLine(WELCOME_STRING);

        try {
            for (;;)
            {
                Console.Write("-> ");
                var input = Console.ReadLine();
                if (input == null)
                    throw new EndOfStreamException();

                switch (input.Trim()) {
                    case "": break;
                    case "people":
                        PrintPeople();
                        break;
                    case "groups":
                        PrintGroups();
                        break;
                    case "courses":
                        PrintCourses();
                        break;
                    case "terms":
                        PrintTerms();
                        break;
                    case "sheet":
                        ShowMarkSheet();
                        break;
                    case "mark":
                        HandleMark();
                        break;
                    case var unknown:
                        Console.WriteLine($"Неизвестная команда: {unknown}");
                        break;
                }
            }
        }
        catch (EndOfStreamException) {}
        finally
        {
            context.SaveChanges();
            context.Dispose();
            Console.WriteLine();
        }
    }

    private static Func<string, (bool, TEntity?)> entityFinder<TEntity>(
        DbSet<TEntity> table,
        string notFoundMessage
    ) where TEntity : class
    {
        return input =>
        {
            if (int.TryParse(input, out var id))
            {
                var entity = table.Find(id);
                if (entity != null)
                {
                    return (true, entity);
                }
                else
                {
                    Console.WriteLine(notFoundMessage);
                    return (false, default);
                }
            }
            else
            {
                return (false, default);
            }
        };
    }

    static void HandleMark()
    {
        var course = Ask(
            "ИД курса (? = показать список): ",
            entityFinder(context.Courses, "Курс не найден"),
            PrintCourses
        );
        var student = Ask(
            "ИД студента (? = показать список): ",
            entityFinder(context.Students, "Студент не найден"),
            PrintGroups
        );
        var dateText = Ask(
            "Дата: ",
            input => (!string.IsNullOrEmpty(input), input)
        );
        var date = DateTime.Parse(dateText, null).Date;

        var mark = context.Marks.Find(student.Id, course.Id, date);
        if (mark != null && mark.ReadOnly)
        {
            Console.WriteLine("Оценка защищена от изменений");
        }
        else if (mark != null)
        {
            Console.WriteLine("[Найдена оценка]");
            var answer = Ask(
                "Новая оценка (оставьте пустым, чтобы удалить): ",
                input =>
                string.IsNullOrWhiteSpace(input)
                ? (true, null as uint?)
                : (uint.TryParse(input, out var v), v)
            );

            if (answer == null)
            {
                context.Marks.Remove(mark);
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
            var answer = Ask(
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
            context.Marks.Add(mark);
            Console.WriteLine("Оценка добавлена");
        }

        context.SaveChanges();
    }

    /// <summary>
    /// Запрашивает у пользователя некоторое значение.  Если пользователь вводит
    /// некорректное значение, то ему предлагается ввод снова.
    /// </summary>
    /// <param name="prompt">текст приглашения</param>
    /// <param name="retriever">
    /// функция, которая обрабатывает пользовательский ввод
    /// </param>
    /// <param name="help">
    /// необязательное действие, которое вызывается при вводе вопросительного
    /// знака
    /// </param>
    static T Ask<T>(
        string prompt,
        Func<string, (bool, T?)> retriever,
        Action? help = null
    )
    {
        for (;;)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input == null)
                throw new EndOfStreamException();

            input = input.Trim();
            if (help != null && input == "?")
            {
                help();
                continue;
            }

            var (ok, result) = retriever(input);
            if (ok)
                return result!;
        }
    }

    static void PrintPeople()
    {
        foreach (var person in context.People.OrderBy(p => p.FamilyName).ToList())
        {
            switch (person)
            {
                case Student s:
                    context.Entry(s).Navigation("Group").Load();
                    break;
                case UniversityStaff u:
                    context.Entry(u).Navigation("Position").Load();
                    break;
                default:
                    throw new ArgumentException("Invalid person type");
            }
            Console.WriteLine(person);
        }
    }

    static void PrintGroups()
    {
        foreach (var group_ in context.Groups.Include(g => g.Students))
        {
            Console.WriteLine($"  Группа {group_.Name}, {group_.EnrollYear} год поступления");
            foreach (var student in group_.Students.OrderBy(v => v.FamilyName))
            {
                Console.WriteLine($"    <{student.Id}> {student.FamilyName.ToUpper()} {student.GivenName}");
            }
        }
    }

    static void PrintCourses()
    {
        foreach (var course in context.Courses)
            Console.WriteLine($"  <{course.Id}> {course.Name} ({course.Credits} з.е.)");
    }

    static void PrintTerms()
    {
        foreach (var term in context.Terms)
            Console.WriteLine($"  {term.Name} ({term.StartDate:dd.MM.yyyy}–{term.EndDate:dd.MM.yyyy})");
    }

    static void ShowMarkSheet()
    {
        var terms = context.Terms.ToList();
        var marks = context.Marks
            .Include(m => m.Course)
            .Include(m => m.Student)
            .ThenInclude(s => s.Group)
            .ToList();

        var data =
            from m in marks
            orderby m.Date
            group m by terms.Find(
                term => m.Date >= term.StartDate && m.Date < term.EndDate
            ) into byterms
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
                    var group_ = g3.Key;
                    Console.WriteLine($"    {group_.Name}");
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
}
