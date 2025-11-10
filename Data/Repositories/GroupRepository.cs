using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class GroupRepository
    {
        private readonly MarkSheetContext _context;

        public GroupRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public List<Domain.Entities.Group> GetAll()
        {
            return _context.Groups
                .Include(g => g.Students)
                .Select(g => ToDomain(g))
                .ToList();
        }

        public Domain.Entities.Group? GetById(int id)
        {
            var group = _context.Groups
                .Include(g => g.Students)
                .FirstOrDefault(g => g.Id == id);
            return group != null ? ToDomain(group) : null;
        }

        private static Domain.Entities.Group ToDomain(Data.Entities.Group group)
        {
            return new Domain.Entities.Group(
                group.Id,
                group.Name,
                group.EnrollYear
            );
        }
    }
}