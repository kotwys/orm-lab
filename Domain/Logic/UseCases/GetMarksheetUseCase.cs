using Data.Repositories;
using Domain.Entities;

namespace Domain.Logic.UseCases
{
    public class GetMarksheetUseCase
    {
        private readonly MarkRepository _markRepository;
        private readonly TermRepository _termRepository;
        private readonly StudentRepository _studentRepository;
        private readonly CourseRepository _courseRepository;
        private readonly GroupRepository _groupRepository;

        public GetMarksheetUseCase(
            MarkRepository markRepository, 
            TermRepository termRepository,
            StudentRepository studentRepository,
            CourseRepository courseRepository,
            GroupRepository groupRepository)
        {
            _markRepository = markRepository;
            _termRepository = termRepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _groupRepository = groupRepository;
        }

        public MarksheetData Execute()
        {
            var terms = _termRepository.GetAll();
            var marks = _markRepository.GetAll();
            var students = _studentRepository.GetLookup();
            var courses = _courseRepository.GetLookup();
            var groups = _groupRepository.GetLookup();

            var marksWithDetails = marks.Select(mark => new
            {
                Mark = mark,
                Student = students[mark.StudentId],
                Course = courses[mark.CourseId]
            }).ToList();

            var hierarchicalData = marksWithDetails
                .GroupBy(x => terms.Find(term => term.Contains(x.Mark.Date)))
                .Select(termGroup => new TermData(
                    termGroup.Key,
                    termGroup
                        .GroupBy(x => x.Course)
                        .Select(courseGroup => new CourseData(
                            courseGroup.Key,
                            courseGroup
                                .GroupBy(x => x.Student.GroupId)
                                .Select(groupGroup => new GroupData(
                                    groups[groupGroup.Key],
                                    groupGroup
                                        .GroupBy(x => x.Student)
                                        .Select(studentGroup => new StudentMarksData(
                                            studentGroup.Key,
                                            studentGroup.Select(x => x.Mark).OrderBy(m => m.Date).ToList()
                                        ))
                                        .OrderBy(s => s.Student.FamilyName)
                                        .ToList()
                                ))
                                .OrderBy(g => g.Group!.Name)
                                .ToList()
                        ))
                        .OrderBy(c => c.Course.Name)
                        .ToList()
                ))
                .OrderBy(t => t.Term?.StartDate)
                .ToList();

            return new MarksheetData(hierarchicalData);
        }
    }

    public record MarksheetData(List<TermData> Terms);
    public record TermData(Term? Term, List<CourseData> Courses);
    public record CourseData(Course Course, List<GroupData> Groups);
    public record GroupData(Group Group, List<StudentMarksData> Students);
    public record StudentMarksData(Student Student, List<Mark> Marks);
}
