using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class GroupRepository
    {
        private readonly MarkSheetContext _context;

        public GroupRepository(MarkSheetContext context) =>
            _context = context;

        public List<Domain.Entities.Group> GetAll() =>
            _context.Groups.Select(g => g.ToDomain()).ToList();

        public Domain.Entities.Group? GetById(int id) =>
            _context.Groups
                .FirstOrDefault(g => g.Id == id)?
                .ToDomain();
    }
}
