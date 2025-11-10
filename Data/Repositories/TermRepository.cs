using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class TermRepository
    {
        private readonly MarkSheetContext _context;

        public TermRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public List<Domain.Entities.Term> GetAll()
        {
            return _context.Terms
                .Select(t => ToDomain(t))
                .ToList();
        }

        private static Domain.Entities.Term ToDomain(Data.Entities.Term term)
        {
            return new Domain.Entities.Term(
                term.StartDate,
                term.EndDate,
                term.Name
            );
        }
    }
}