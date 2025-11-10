using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class UniversityStaffRepository
    {
        private readonly MarkSheetContext _context;

        public UniversityStaffRepository(MarkSheetContext context) =>
            _context = context;

        public List<Domain.Entities.UniversityStaff> GetAll() =>
            _context.UniversityStaff
                .Include(u => u.Position)
                .Select(u => u.ToDomain())
                .ToList();
    }
}
