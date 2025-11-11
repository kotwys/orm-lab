using Domain.Entities;
using Data.Repositories;

namespace Domain.Logic.Interactors
{
    public class ManageMarksInteractor
    {
        private readonly MarkRepository _markRepository;
        private readonly StudentRepository _studentRepository;
        private readonly CourseRepository _courseRepository;

        public ManageMarksInteractor(
            MarkRepository markRepository,
            StudentRepository studentRepository,
            CourseRepository courseRepository)
        {
            _markRepository = markRepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
        }

        public MarkOperationResult CreateMark(int studentId, int courseId, DateTime date, uint value)
        {
            var student = _studentRepository.GetById(studentId);
            var course = _courseRepository.GetById(courseId);

            if (student == null)
                return new MarkOperationResult(false, "Студент не найден");
            if (course == null)
                return new MarkOperationResult(false, "Курс не найден");

            var existingMark = _markRepository.Find(studentId, courseId, date);
            if (existingMark != null)
                return new MarkOperationResult(false, "Оценка уже существует");

            var mark = new Mark(studentId, courseId, date, value, false);
            _markRepository.Add(mark);

            return new MarkOperationResult(true, "Оценка добавлена");
        }

        public MarkOperationResult UpdateMark(int studentId, int courseId, DateTime date, uint? value)
        {
            var existingMark = _markRepository.Find(studentId, courseId, date);
            if (existingMark == null)
                return new MarkOperationResult(false, "Оценка не найдена");

            if (existingMark.ReadOnly)
                return new MarkOperationResult(false, "Оценка защищена от изменений");

            if (value == null)
            {
                _markRepository.Delete(studentId, courseId, date);
                return new MarkOperationResult(true, "Оценка удалена");
            }
            else
            {
                var updatedMark = existingMark with { Value = value.Value };
                _markRepository.Update(updatedMark);
                return new MarkOperationResult(true, "Оценка изменена");
            }
        }

        public Mark? GetMark(int studentId, int courseId, DateTime date)
        {
            return _markRepository.Find(studentId, courseId, date);
        }
    }

    public record MarkOperationResult(bool Success, string Message);
}