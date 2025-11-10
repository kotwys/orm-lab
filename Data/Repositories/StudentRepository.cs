using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class StudentRepository
    {
        private readonly MarkSheetContext _context;

        public StudentRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public List<Domain.Entities.Student> GetAll()
        {
            return _context.Students
                .Include(s => s.Group)
                .Select(s => ToDomain(s))
                .ToList();
        }

        public Domain.Entities.Student? GetById(int id)
        {
            var student = _context.Students
                .Include(s => s.Group)
                .FirstOrDefault(s => s.Id == id);
            return student != null ? ToDomain(student) : null;
        }

        private static Domain.Entities.Student ToDomain(Data.Entities.Student student)
        {
            return new Domain.Entities.Student(
                student.Id,
                student.FamilyName,
                student.GivenName,
                student.GroupId,
                student.Group.Name,
                student.Group.EnrollYear
            );
        }
    }
}