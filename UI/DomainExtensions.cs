using UI.Entities;

namespace UI
{
    public static class DomainExtensions
    {
        public static Person ToUI(this Domain.Entities.Person person) =>
            person switch
            {
                Domain.Entities.Student s => s.ToUI(),
                Domain.Entities.UniversityStaff u => u.ToUI(),
                _ => throw new ArgumentException(
                    "Unknown Person type", person.GetType().FullName
                ),
            };

        public static Student ToUI(this Domain.Entities.Student student) =>
            new(
                student.Id,
                student.FamilyName,
                student.GivenName,
                student.GroupId,
                student.GroupName,
                student.EnrollYear
            );

        public static UniversityStaff ToUI(this Domain.Entities.UniversityStaff staff) =>
            new(
                staff.Id,
                staff.FamilyName,
                staff.GivenName,
                staff.PositionId,
                staff.PositionName
            );

        public static Group ToUI(this Domain.Entities.Group group_) =>
            new(
                group_.Id,
                group_.Name,
                group_.EnrollYear
            );

        public static Course ToUI(this Domain.Entities.Course course) =>
            new(
                course.Id,
                course.Name,
                course.Credits
            );

        public static Term ToUI(this Domain.Entities.Term term) =>
            new(
                term.StartDate,
                term.EndDate,
                term.Name
            );

        public static Mark ToUI(this Domain.Entities.Mark mark) =>
            new(
                mark.StudentId,
                mark.CourseId,
                mark.Date,
                mark.Value,
                mark.ReadOnly
            );
    }
}
