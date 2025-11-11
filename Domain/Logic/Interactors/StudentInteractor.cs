using Data.Repositories;
using Domain.Entities;

namespace Domain.Logic.Interactors
{
    public class StudentInteractor
    {
        private readonly StudentRepository studentRepository;

        public StudentInteractor(StudentRepository courseRepository) =>
            this.studentRepository = courseRepository;

        public IEnumerable<Student> GetAll() =>
            studentRepository.GetAll();

        public Student? GetById(int id) =>
            studentRepository.GetById(id);
    }
}
