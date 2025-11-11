using Data;
using Data.Repositories;
using Domain.Logic.Interactors;
using Domain.Logic.UseCases;
using UI;

var context = new MarkSheetContext();

var markRepository = new MarkRepository(context);
var studentRepository = new StudentRepository(context);
var courseRepository = new CourseRepository(context);
var groupRepository = new GroupRepository(context);
var termRepository = new TermRepository(context);
var universityStaffRepository = new UniversityStaffRepository(context);

var getMarksheetUseCase = new GetMarksheetUseCase(
    markRepository, termRepository,
    studentRepository, courseRepository, groupRepository
);
var getPeopleUseCase = new GetPeopleUseCase(
    studentRepository, universityStaffRepository
);
var getGroupsUseCase = new GetGroupsUseCase(
    groupRepository, studentRepository
);
var getTermsUseCase = new GetTermsUseCase(termRepository);
var courseInteractor = new CourseInteractor(courseRepository);
var studentInteractor = new StudentInteractor(studentRepository);
var manageMarksInteractor = new ManageMarksInteractor(
    markRepository, studentRepository, courseRepository
);

var io = new ConsoleIO(
    getMarksheetUseCase, getPeopleUseCase, getGroupsUseCase, getTermsUseCase,
    courseInteractor, studentInteractor, manageMarksInteractor
);
try
{
    io.Loop();
}
finally
{
    context.SaveChanges();
    context.Dispose();
}
