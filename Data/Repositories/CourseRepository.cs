using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class CourseRepository
    {
        private readonly MarkSheetContext _context;

        public CourseRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public List<Domain.Entities.Course> GetAll()
        {
            return _context.Courses
                .Select(c => ToDomain(c))
                .ToList();
        }

        public Domain.Entities.Course? GetById(int id)
        {
            var course = _context.Courses.Find(id);
            return course != null ? ToDomain(course) : null;
        }

        private static Domain.Entities.Course ToDomain(Data.Entities.Course course)
        {
            return new Domain.Entities.Course(
                course.Id,
                course.Name,
                course.Credits
            );
        }
    }
}