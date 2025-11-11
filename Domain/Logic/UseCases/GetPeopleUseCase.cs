using Data.Repositories;
using Domain.Entities;

namespace Domain.Logic.UseCases
{
    public class GetPeopleUseCase
    {
        private readonly StudentRepository _studentRepository;
        private readonly UniversityStaffRepository _universityStaffRepository;

        public GetPeopleUseCase(
            StudentRepository studentRepository,
            UniversityStaffRepository universityStaffRepository)
        {
            _studentRepository = studentRepository;
            _universityStaffRepository = universityStaffRepository;
        }

        public IEnumerable<Person> Execute()
        {
            var students = _studentRepository.GetAll()
                .Select(s => s as Person);
            var staff = _universityStaffRepository.GetAll()
                .Select(u => u as Person);

            return students.Concat(staff).OrderBy(p => p.FamilyName);
        }
    }
}
