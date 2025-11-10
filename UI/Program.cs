using Data;
using Data.Repositories;
using Domain.UseCases;
using Domain.Interactors;
using Domain.Entities;
using UI.Entities;
using static UI.DomainExtensions;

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
    static MarkRepository markRepository = null!;
    static StudentRepository studentRepository = null!;
    static CourseRepository courseRepository = null!;
    static GroupRepository groupRepository = null!;
    static TermRepository termRepository = null!;
    static UniversityStaffRepository universityStaffRepository = null!;
    static GetMarksheetUseCase getMarksheetUseCase = null!;
    static ManageMarksInteractor manageMarksInteractor = null!;

    public static void Main()
    {
        context = new MarkSheetContext();
        
        markRepository = new MarkRepository(context);
        studentRepository = new StudentRepository(context);
        courseRepository = new CourseRepository(context);
        groupRepository = new GroupRepository(context);
        termRepository = new TermRepository(context);
        universityStaffRepository = new UniversityStaffRepository(context);
        
        getMarksheetUseCase = new GetMarksheetUseCase(
            markRepository, termRepository, studentRepository, courseRepository, groupRepository);
        manageMarksInteractor = new ManageMarksInteractor(
            markRepository, studentRepository, courseRepository);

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

    static void HandleMark()
    {
        var course = Ask(
            "ИД курса (? = показать список): ",
            entityFinder(courseRepository.GetById, "Курс не найден"),
            PrintCourses
        );
        var student = Ask(
            "ИД студента (? = показать список): ",
            entityFinder(studentRepository.GetById, "Студент не найден"),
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

        context.SaveChanges();
    }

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
        var students = studentRepository.GetAll()
            .Select(s => s.ToUI() as Person)
            .ToList();
        var staff = universityStaffRepository.GetAll()
            .Select(u => u.ToUI() as Person)
            .ToList();

        var people = students.Concat(staff).OrderBy(p => p.FamilyName);

        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }

    static void PrintGroups()
    {
        var groups = groupRepository.GetAll();
        var students = studentRepository.GetAll();

        foreach (var group_ in groups)
        {
            Console.WriteLine(group_.ToUI());
            
            var groupStudents = students
                .Where(s => s.GroupId == group_.Id)
                .OrderBy(s => s.FamilyName)
                .Select(s => s.ToUI());

            foreach (var student in groupStudents)
            {
                Console.WriteLine($"    {student.ShowInGroup()}");
            }
        }
    }

    static void PrintCourses()
    {
        var courses = courseRepository.GetAll();
        foreach (var course in courses)
        {
            Console.WriteLine(course.ToUI());
        }
    }

    static void PrintTerms()
    {
        var terms = termRepository.GetAll();
        foreach (var term in terms)
        {
            Console.WriteLine(term.ToUI());
        }
    }

    static void ShowMarkSheet()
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
