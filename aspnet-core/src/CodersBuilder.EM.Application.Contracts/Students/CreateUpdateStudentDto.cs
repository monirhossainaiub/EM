using CodersBuilder.EM.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace CodersBuilder.EM.Students
{
    public class CreateUpdateStudentDto
    {
        [Required]
        [StringLength(StudentConsts.MaxNameLength)]
        public string Name { get; set; }

        [Required]
        public int RollNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; } // Assuming DateOfBirth is nullable

        [StringLength(StudentConsts.MaxContactNumberLength)]
        public string ContactNumber { get; set; }

        [StringLength(StudentConsts.MaxAddressLength)]
        public string Address { get; set; }

        [StringLength(StudentConsts.MaxEmailLength)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EnrollmentDate { get; set; } // Nullable EnrollmentDate

        public float? Grade { get; set; } // Nullable Grade
    }
}
