using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class StudentRepository
    {
        private readonly MarkSheetContext _context;

        public StudentRepository(MarkSheetContext context) =>
            _context = context;

        public List<Domain.Entities.Student> GetAll() =>
            _context.Students
                .Include(s => s.Group)
                .Select(s => s.ToDomain())
                .ToList();

        public IDictionary<int, Domain.Entities.Student> GetLookup() =>
            _context.Students
                .Include(s => s.Group)
                .Select(s => s.ToDomain())
                .ToDictionary(s => s.Id);

        public Domain.Entities.Student? GetById(int id) =>
            _context.Students
                .Include(s => s.Group)
                .FirstOrDefault(s => s.Id == id)?
                .ToDomain();
    }
}
