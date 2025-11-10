using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class TermRepository
    {
        private readonly MarkSheetContext _context;

        public TermRepository(MarkSheetContext context) =>
            _context = context;

        public List<Domain.Entities.Term> GetAll() =>
            _context.Terms
                .Select(t => t.ToDomain())
                .ToList();
    }
}
