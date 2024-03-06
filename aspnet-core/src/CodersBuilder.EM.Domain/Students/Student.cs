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
        public string Gender { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public float Grade { get; set; }
    }
}
