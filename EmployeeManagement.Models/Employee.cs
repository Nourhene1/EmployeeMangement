using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee  // <= IMPORTANT
    {
        public int EmployeeId { get; set; }
        [Required(ErrorMessage ="FristName is mandotary")]
        [MinLength (2)]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Department Department { get; set; }
        public string PhotoPath { get; set; }
        public int DepartmentId { get; set; }
    }

    public enum Gender  // <= IMPORTANT
    {
        Male,
        Female,
        Other
    }
}
