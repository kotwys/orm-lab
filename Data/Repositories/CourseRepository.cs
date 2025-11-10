using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class CourseRepository
    {
        private readonly MarkSheetContext _context;

        public CourseRepository(MarkSheetContext context) =>
            _context = context;

        public List<Domain.Entities.Course> GetAll() =>
            _context.Courses.Select(c => c.ToDomain()).ToList();

        public IDictionary<int, Domain.Entities.Course> GetLookup() =>
            _context.Courses.Select(c => c.ToDomain()).ToDictionary(c => c.Id);

        public Domain.Entities.Course? GetById(int id) =>
            _context.Courses.Find(id)?.ToDomain();
    }
}
