using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore01.Models
{
    public class Instructor
    {
 
        public int InstructorId { get; set; }
        public string? Name { get; set; }
        public double Bouns { get; set; }
        public double Salary { get; set; }
        public string? Address { get; set; }
        public double HourRate { get; set; }

        [InverseProperty(nameof(Department.Manager))]
        public  Department ManageDepartment { get; set; }

        [ForeignKey(nameof(WorkForDepartment))]
        public int? DepartmentId { get; set; }

        [InverseProperty(nameof(Department.Instructors))]
        public Department WorkForDepartment { get; set; }
        public ICollection<CourseIns> CourseIns { get; set; } = new HashSet<CourseIns>();

    }
}
