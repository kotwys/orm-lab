using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class UniversityStaffRepository
    {
        private readonly MarkSheetContext _context;

        public UniversityStaffRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public List<Domain.Entities.UniversityStaff> GetAll()
        {
            return _context.UniversityStaff
                .Include(u => u.Position)
                .Select(u => ToDomain(u))
                .ToList();
        }

        private static Domain.Entities.UniversityStaff ToDomain(Data.Entities.UniversityStaff staff)
        {
            return new Domain.Entities.UniversityStaff(
                staff.Id,
                staff.FamilyName,
                staff.GivenName,
                staff.PositionId,
                staff.Position.Name
            );
        }
    }
}