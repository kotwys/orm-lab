using Data.Repositories;
using Domain.Entities;

namespace Domain.Logic.Interactors
{
    public class CourseInteractor
    {
        private readonly CourseRepository courseRepository;

        public CourseInteractor(CourseRepository courseRepository) =>
            this.courseRepository = courseRepository;

        public IEnumerable<Course> GetAll() =>
            courseRepository.GetAll();

        public Course? GetById(int id) =>
            courseRepository.GetById(id);
    }
}
