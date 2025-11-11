using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class MarkRepository
    {
        private readonly MarkSheetContext _context;

        public MarkRepository(MarkSheetContext context) =>
            _context = context;

        public Domain.Entities.Mark? Find(
            int studentId, int courseId, DateTime date
        ) =>
            _context.Marks.Find(studentId, courseId, date)?.ToDomain();

        public void Add(Domain.Entities.Mark mark)
        {
            var entity = new Data.Entities.Mark
            {
                StudentId = mark.StudentId,
                CourseId = mark.CourseId,
                Date = mark.Date,
                Value = mark.Value,
                ReadOnly = mark.ReadOnly
            };
            _context.Marks.Add(entity);
            _context.SaveChanges();
        }

        public void Update(Domain.Entities.Mark mark)
        {
            var entity = _context.Marks.Find(
                mark.StudentId,
                mark.CourseId,
                mark.Date
            );
            if (entity != null)
            {
                entity.Value = mark.Value;
            }
            _context.SaveChanges();
        }

        public void Delete(int studentId, int courseId, DateTime date)
        {
            var entity = _context.Marks.Find(studentId, courseId, date);
            if (entity != null)
            {
                _context.Marks.Remove(entity);
            }
            _context.SaveChanges();
        }

        public List<Domain.Entities.Mark> GetAll() =>
            _context.Marks.Select(m => m.ToDomain()).ToList();
    }
}
