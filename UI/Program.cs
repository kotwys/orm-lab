using Data;
using Data.Repositories;
using Domain.UseCases;
using Domain.Interactors;
using Domain.Entities;
using UI.Entities;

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

            var result = manageMarksInteractor.UpdateMark(student.Id, course.Id, date, answer);
            Console.WriteLine(result.Message);
        }
        else
        {
            var answer = Ask(
                "Поставить новую оценку: ",
                input => (uint.TryParse(input, out var v), v)
            );
            var result = manageMarksInteractor.CreateMark(student.Id, course.Id, date, answer);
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
        var students = studentRepository.GetAll();
        var staff = universityStaffRepository.GetAll();
        
        var studentEntities = students.Select(s => ToUI(s)).ToList();
        var staffEntities = staff.Select(u => ToUI(u)).ToList();
        
        var people = studentEntities.Cast<object>()
            .Concat(staffEntities.Cast<object>())
            .OrderBy(p => ((dynamic)p).FamilyName)
            .ToList();

        foreach (var person in people)
        {
            Console.WriteLine(person);
        }
    }

    static void PrintGroups()
    {
        var groups = groupRepository.GetAll();
        var students = studentRepository.GetAll();

        foreach (var group in groups)
        {
            var uiGroup = ToUI(group);
            Console.WriteLine(uiGroup);
            
            var groupStudents = students
                .Where(s => s.GroupId == group.Id)
                .OrderBy(s => s.FamilyName)
                .Select(s => ToUI(s));
                
            foreach (var student in groupStudents)
            {
                Console.WriteLine($"    <{student.Id}> {student.FamilyName.ToUpper()} {student.GivenName}");
            }
        }
    }

    static void PrintCourses()
    {
        var courses = courseRepository.GetAll();
        foreach (var course in courses)
        {
            var uiCourse = ToUI(course);
            Console.WriteLine(uiCourse);
        }
    }

    static void PrintTerms()
    {
        var terms = termRepository.GetAll();
        foreach (var term in terms)
        {
            var uiTerm = ToUI(term);
            Console.WriteLine(uiTerm);
        }
    }

    static void ShowMarkSheet()
    {
        var marksheetData = getMarksheetUseCase.Execute();

        foreach (var termData in marksheetData.Terms)
        {
            var term = termData.Term != null ? ToUI(termData.Term) : null;
            Console.WriteLine(term != null ? term.Name : "Неизвестный семестр");
            
            foreach (var courseData in termData.Courses)
            {
                var uiCourse = ToUI(courseData.Course);
                Console.WriteLine($"  {uiCourse}");
                
                foreach (var groupData in courseData.Groups)
                {
                    if (groupData.Group != null)
                    {
                        var uiGroup = ToUI(groupData.Group);
                        Console.WriteLine($"    {uiGroup.Name}");
                        
                        foreach (var studentData in groupData.Students)
                        {
                            var uiStudent = ToUI(studentData.Student);
                            Console.WriteLine($"      <{uiStudent.Id}> {uiStudent.FamilyName.ToUpper()} {uiStudent.GivenName}");
                            
                            foreach (var mark in studentData.Marks)
                            {
                                var uiMark = ToUI(mark);
                                Console.WriteLine($"        {uiMark}");
                            }
                        }
                    }
                }
            }
        }
    }

    

    static UI.Entities.Student ToUI(Domain.Entities.Student student)
    {
        return new UI.Entities.Student
        {
            Id = student.Id,
            FamilyName = student.FamilyName,
            GivenName = student.GivenName,
            GroupId = student.GroupId,
            GroupName = student.GroupName,
            EnrollYear = student.EnrollYear
        };
    }

    static UI.Entities.UniversityStaff ToUI(Domain.Entities.UniversityStaff staff)
    {
        return new UI.Entities.UniversityStaff
        {
            Id = staff.Id,
            FamilyName = staff.FamilyName,
            GivenName = staff.GivenName,
            PositionId = staff.PositionId,
            PositionName = staff.PositionName
        };
    }

    static UI.Entities.Group ToUI(Domain.Entities.Group group)
    {
        return new UI.Entities.Group
        {
            Id = group.Id,
            Name = group.Name,
            EnrollYear = group.EnrollYear
        };
    }

    static UI.Entities.Course ToUI(Domain.Entities.Course course)
    {
        return new UI.Entities.Course
        {
            Id = course.Id,
            Name = course.Name,
            Credits = course.Credits
        };
    }

    static UI.Entities.Term ToUI(Domain.Entities.Term term)
    {
        return new UI.Entities.Term
        {
            StartDate = term.StartDate,
            EndDate = term.EndDate,
            Name = term.Name
        };
    }

    static UI.Entities.Mark ToUI(Domain.Entities.Mark mark)
    {
        return new UI.Entities.Mark
        {
            StudentId = mark.StudentId,
            CourseId = mark.CourseId,
            Date = mark.Date,
            Value = mark.Value,
            ReadOnly = mark.ReadOnly
        };
    }
}