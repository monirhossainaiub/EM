using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace CodersBuilder.EM.Students
{
    public class StudentAppService :
    CrudAppService<
        Student, //The Student entity
        StudentDto, //Used to show Students
        Guid, //Primary key of the Student entity
        PagedAndSortedResultRequestDto, //Used for paging/sorting
        CreateUpdateStudentDto>, //Used to create/update a Student
    IStudentAppService //implement the IStudentAppService
    {
        public StudentAppService(IRepository<Student, Guid> repository)
            : base(repository)
        {
            //GetPolicyName = StudentStorePermissions.Students.Default;
            //GetListPolicyName = StudentStorePermissions.Students.Default;
            //CreatePolicyName = StudentStorePermissions.Students.Create;
            //UpdatePolicyName = StudentStorePermissions.Students.Edit;
            //DeletePolicyName = StudentStorePermissions.Students.Delete;
        }
    }

}
