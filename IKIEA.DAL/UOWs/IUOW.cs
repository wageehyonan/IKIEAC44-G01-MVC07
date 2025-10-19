using IKIEA.DAL.Reposatories.DepartmentRepo;
using IKIEA.DAL.Reposatories.EmployeeRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.UOWs
{
    public interface IUOW
    {
        public IDepartmentReposatory _departmentReposatory {  get; set; }
        public IEmployeeReposatory   _employeeReposatory { get; set; }
        public int Complete();
    }
}
