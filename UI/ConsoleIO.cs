using Domain.Logic.UseCases;
using Domain.Logic.Interactors;
using UI.Entities;
using static UI.DomainExtensions;

namespace UI;

class EndOfStreamException : Exception
{
    public EndOfStreamException() : base("EOS") { }
}

public class ConsoleIO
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

    private readonly GetMarksheetUseCase getMarksheetUseCase;
    private readonly GetPeopleUseCase getPeopleUseCase;
    private readonly GetGroupsUseCase getGroupsUseCase;
    private readonly GetTermsUseCase getTermsUseCase;
    private readonly CourseInteractor courseInteractor;
    private readonly StudentInteractor studentInteractor;
    private readonly ManageMarksInteractor manageMarksInteractor;

    public ConsoleIO(
        GetMarksheetUseCase getMarksheetUseCase,
        GetPeopleUseCase getPeopleUseCase,
        GetGroupsUseCase getGroupsUseCase,
        GetTermsUseCase getTermsUseCase,
        CourseInteractor courseInteractor,
        StudentInteractor studentInteractor,
        ManageMarksInteractor manageMarksInteractor)
    {
        this.getMarksheetUseCase = getMarksheetUseCase;
        this.getPeopleUseCase = getPeopleUseCase;
        this.getGroupsUseCase = getGroupsUseCase;
        this.getTermsUseCase = getTermsUseCase;
        this.courseInteractor = courseInteractor;
        this.studentInteractor = studentInteractor;
        this.manageMarksInteractor = manageMarksInteractor;
    }

    public void Loop()
    {
        Console.WriteLine(WELCOME_STRING);
        try
        {
            for (;;)
            {
                Console.Write("-> ");
                var input = Console.ReadLine();
                if (input == null)
                    throw new EndOfStreamException();

                switch (input.Trim())
                {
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
        catch (EndOfStreamException) { }
        finally
        {
            Console.WriteLine();
        }
    }

    static Func<string, (bool, TEntity?)> entityFinder<TEntity>(
        Func<int, TEntity?> findById,
        string notFoundMessage
    ) where TEntity : class
    {
        return input =>
        {
            if (int.TryParse(input, out var id))
            {
                var entity = findById(id);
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

    static T Ask<T>(
        string prompt,
        Func<string, (bool, T?)> retriever,
        Action? help = null)
    {
        for (; ; )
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

    private void HandleMark()
    {
        var course = Ask(
            "ИД курса (? = показать список): ",
            entityFinder(courseInteractor.GetById, "Курс не найден"),
            PrintCourses
        );
        var student = Ask(
            "ИД студента (? = показать список): ",
            entityFinder(studentInteractor.GetById, "Студент не найден"),
            PrintGroups
        );
        var dateText = Ask(
            "Дата: ",
            input => (!string.IsNullOrEmpty(input), input)
        );
        var date = DateTime.Parse(dateText, null).Date;

        var mark = manageMarksInteractor.GetMark(student.Id, course.Id, date);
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

            var result = manageMarksInteractor.UpdateMark(
                student.Id, course.Id, date, answer
            );
            Console.WriteLine(result.Message);
        }
        else
        {
            var answer = Ask(
                "Поставить новую оценку: ",
                input => (uint.TryParse(input, out var v), v)
            );
            var result = manageMarksInteractor.CreateMark(
                student.Id, course.Id, date, answer
            );
            Console.WriteLine(result.Message);
        }
    }

    private void PrintPeople()
    {
        var people = getPeopleUseCase.Execute();
        foreach (var person in people)
        {
            Console.WriteLine(person.ToUI());
        }
    }

    private void PrintGroups()
    {
        var groupsWithStudents = getGroupsUseCase.Execute();
        foreach (var groupData in groupsWithStudents)
        {
            Console.WriteLine(groupData.Group.ToUI());
            foreach (var student in groupData.Students)
            {
                Console.WriteLine($"    {student.ToUI().ShowInGroup()}");
            }
        }
    }

    private void PrintCourses()
    {
        var courses = courseInteractor.GetAll();
        foreach (var course in courses)
        {
            Console.WriteLine(course.ToUI());
        }
    }

    private void PrintTerms()
    {
        var terms = getTermsUseCase.Execute();
        foreach (var term in terms)
        {
            Console.WriteLine(term.ToUI());
        }
    }

    private void ShowMarkSheet()
    {
        var marksheetData = getMarksheetUseCase.Execute();
        foreach (var termData in marksheetData.Terms)
        {
            var term = termData.Term?.ToUI();
            Console.WriteLine(term?.Name ?? "Неизвестный семестр");
            foreach (var courseData in termData.Courses)
            {
                var uiCourse = courseData.Course.ToUI();
                Console.WriteLine($"  {uiCourse}");
                foreach (var groupData in courseData.Groups)
                {
                    var uiGroup = groupData.Group.ToUI();
                    Console.WriteLine($"    {uiGroup.Name}");
                    foreach (var studentData in groupData.Students)
                    {
                        var uiStudent = studentData.Student.ToUI();
                        Console.WriteLine($"      {uiStudent.ShowInGroup()}");
                        foreach (var mark in studentData.Marks)
                        {
                            var uiMark = mark.ToUI();
                            Console.WriteLine($"        {uiMark}");
                        }
                    }
                }
            }
        }
    }
}
