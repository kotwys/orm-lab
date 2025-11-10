using Microsoft.EntityFrameworkCore;
using Data.Entities;
using Domain.Entities;

namespace Data.Repositories
{
    public class MarkRepository
    {
        private readonly MarkSheetContext _context;

        public MarkRepository(MarkSheetContext context)
        {
            _context = context;
        }

        public Domain.Entities.Mark? Find(int studentId, int courseId, DateTime date)
        {
            var mark = _context.Marks.Find(studentId, courseId, date);
            return mark != null ? ToDomain(mark) : null;
        }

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
        }

        public void Update(Domain.Entities.Mark mark)
        {
            var entity = _context.Marks.Find(mark.StudentId, mark.CourseId, mark.Date);
            if (entity != null)
            {
                entity.Value = mark.Value;
                entity.ReadOnly = mark.ReadOnly;
            }
        }

        public void Delete(int studentId, int courseId, DateTime date)
        {
            var entity = _context.Marks.Find(studentId, courseId, date);
            if (entity != null)
            {
                _context.Marks.Remove(entity);
            }
        }

        public List<Domain.Entities.Mark> GetAll()
        {
            return _context.Marks
                .Include(m => m.Course)
                .Include(m => m.Student)
                .ThenInclude(s => s.Group)
                .Select(m => ToDomain(m))
                .ToList();
        }

        private static Domain.Entities.Mark ToDomain(Data.Entities.Mark mark)
        {
            return new Domain.Entities.Mark(
                mark.StudentId,
                mark.CourseId,
                mark.Date,
                mark.Value,
                mark.ReadOnly
            );
        }
    }
}