using Data.Repositories;
using Domain.Entities;

namespace Domain.Logic.UseCases
{
    public class GetGroupsUseCase
    {
        private readonly GroupRepository _groupRepository;
        private readonly StudentRepository _studentRepository;

        public GetGroupsUseCase(
            GroupRepository groupRepository,
            StudentRepository studentRepository)
        {
            _groupRepository = groupRepository;
            _studentRepository = studentRepository;
        }

        public IEnumerable<GroupWithStudents> Execute()
        {
            var groups = _groupRepository.GetAll();
            var students = _studentRepository.GetAll();

            return groups.Select(group_ =>
            {
                var groupStudents = students
                    .Where(s => s.GroupId == group_.Id)
                    .OrderBy(s => s.FamilyName)
                    .ToList();

                return new GroupWithStudents(group_, groupStudents);
            });
        }
    }

    public record GroupWithStudents(Group Group, List<Student> Students);
}
