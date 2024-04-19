using CodersBuilder.EM.Enums;
using System;
using Volo.Abp.Application.Dtos;

namespace CodersBuilder.EM.Students
{
    public class StudentDto : AuditedEntityDto<Guid>
    {
        public string Name { get; set; }
        public int RollNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public float Grade { get; set; }
    }
}
