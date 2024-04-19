using CodersBuilder.EM.Enums;
using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace CodersBuilder.EM.Students
{
    public class Student : AuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }
        public int RollNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
        public DateTime? EnrollmentDate { get; set; } = DateTime.Now; 
        public float Grade { get; set; }
    }
}
