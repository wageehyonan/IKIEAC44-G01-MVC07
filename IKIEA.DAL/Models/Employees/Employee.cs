
using IKIEA.DAL.Models.Departments;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.Models.Employees
{
    public class Employee:BaseEntity
    {
        
        public string Name { get; set; } = null!; 
        public int Age  { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public decimal Salary   { get; set; }
        public string? Email {  get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly HiringDate { get; set; }
        public Gender Gender { get; set; }
        public EmployeeType EmployeeType { get; set; }
        [Display(Name="Department")]
        public int? DepartID { get; set; }
        public virtual Department? depart { get; set; }

        public string? ImageName { get; set; }
    }
}
