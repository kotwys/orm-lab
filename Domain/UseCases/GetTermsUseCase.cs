using Data.Repositories;
using Domain.Entities;

namespace Domain.UseCases
{
    public class GetTermsUseCase
    {
        private readonly TermRepository _termRepository;

        public GetTermsUseCase(TermRepository termRepository)
        {
            _termRepository = termRepository;
        }

        public IEnumerable<Term> Execute()
        {
            return _termRepository.GetAll();
        }
    }
}
