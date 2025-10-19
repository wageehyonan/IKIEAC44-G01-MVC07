using IKIEA.DAL.Models.Employees;
using IKIEA.DAL.Reposatories.GenericRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.Reposatories.EmployeeRepo
{
    public interface IEmployeeReposatory:IGenericReposatory<Employee>
    {
        public IEnumerable<Employee> GetAll(bool withtracking = false);

        public Employee GetByID(int id);


        public void Add(Employee Employee);



        public void Update(Employee Employee);



        public void Delete(int id);

        public IEnumerable<Employee> GetAll(string Search_value);
    }
}
