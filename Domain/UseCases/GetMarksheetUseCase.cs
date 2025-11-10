using Domain.Entities;
using Data.Repositories;

namespace Domain.UseCases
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
            var students = _studentRepository.GetAll();
            var courses = _courseRepository.GetAll();
            var groups = _groupRepository.GetAll();

            var marksWithDetails = marks.Select(mark => new
            {
                Mark = mark,
                Student = students.FirstOrDefault(s => s.Id == mark.StudentId),
                Course = courses.FirstOrDefault(c => c.Id == mark.CourseId)
            }).Where(x => x.Student != null && x.Course != null).ToList();

            var hierarchicalData = marksWithDetails
                .GroupBy(x => terms.Find(term => x.Mark.Date >= term.StartDate && x.Mark.Date < term.EndDate))
                .Select(termGroup => new TermData(
                    termGroup.Key,
                    termGroup
                        .GroupBy(x => x.Course)
                        .Select(courseGroup => new CourseData(
                            courseGroup.Key!,
                            courseGroup
                                .GroupBy(x => x.Student!.GroupId)
                                .Select(groupGroup => new GroupData(
                                    groups.FirstOrDefault(g => g.Id == groupGroup.Key),
                                    groupGroup
                                        .GroupBy(x => x.Student)
                                        .Select(studentGroup => new StudentMarksData(
                                            studentGroup.Key!,
                                            studentGroup.Select(x => x.Mark).OrderBy(m => m.Date).ToList()
                                        ))
                                        .OrderBy(s => s.Student.FamilyName)
                                        .ToList()
                                ))
                                .Where(g => g.Group != null)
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
    public record GroupData(Group? Group, List<StudentMarksData> Students);
    public record StudentMarksData(Student Student, List<Mark> Marks);
}