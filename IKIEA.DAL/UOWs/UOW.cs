using IKIEA.DAL.Contexts;
using IKIEA.DAL.Reposatories.DepartmentRepo;
using IKIEA.DAL.Reposatories.EmployeeRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.DAL.UOWs
{
    public class UOW : IUOW
    {
        private readonly ApplicationDbContext _context;

        public UOW(ApplicationDbContext context)
        
        {
            this._context = context;
             _departmentReposatory=new DepartmentReposatory(context);
            _employeeReposatory=new EmployeeReposatory(context);
        }


        public IDepartmentReposatory _departmentReposatory { get ; set  ; }
        public IEmployeeReposatory _employeeReposatory { get  ; set  ; }

        public int Complete()
        {
           return _context.SaveChanges();
        }
    }
}
