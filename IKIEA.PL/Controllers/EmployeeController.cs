using IKIEA.BLL.Dto_s.DepartmentDto_s;
using IKIEA.BLL.Dto_s.EmployeeDto_s;
using IKIEA.BLL.Services.DepartmentServices;
using IKIEA.BLL.Services.EmployeeServices;
using IKIEA.DAL.Models.Shared;
using IKIEA.PL.ViewModels.DepartmentVms;
using IKIEA.PL.ViewModels.EmployeeVms;
using Microsoft.AspNetCore.Mvc;

namespace IKIEA.PL.Controllers
{
    public class EmployeeController : Controller
    {
       
        #region Services Injection && Handel Error For Employee Entity

        private readonly IEmployeeServices EmployeeService;
        private readonly ILogger<EmployeeController> logger;
        private readonly IWebHostEnvironment webhost;
        

        public EmployeeController(IEmployeeServices employee, ILogger<EmployeeController> logger, IWebHostEnvironment webhost)

        {
            this.EmployeeService = employee;
            this.logger = logger;
            this.webhost = webhost;
            
        }
        #endregion


        #region Show All Employees
        public IActionResult Index(string? Search_value)
        {
            if (Search_value != null)
            { return View(EmployeeService.GetSearchedEmployees(Search_value)); }

            else
            {
                var EmpList = EmployeeService.GetAllEmployee();
                return View(EmpList);
            }
        }
        #endregion
        #region Show Employee's Details
        [HttpGet]
        public IActionResult Details(int? Id)
        {
            if (Id == null)
            {
                return BadRequest();
            }


            else
            {
                var EmpShowById = EmployeeService.GetEmployeeById(Id.Value);

                if (EmpShowById == null)
                {
                    return NotFound();

                }
                else
                {
                    return View(EmpShowById);
                }
            }

        }
        #endregion

        #region Employee's  Creation 
        [HttpGet]
        public IActionResult Creation()
        {
            //ViewData["Departments_data"]=depart_Service.GetAllDepartment();
             return View();

        }
        

        public IActionResult Creation(EmployeeViewModel vm)
        {
            if (ModelState.IsValid)
            {
                AddEmployeeDto EmployeeVModel = new AddEmployeeDto()
                {
                    
                    Name = vm.Name,
                    Address = vm.Address,
                    Age = vm.Age,
                    Salary = vm.Salary,
                    IsActive = vm.IsActive,
                    Email = vm.Email,
                    HiringDate = vm.HiringDate,
                    Image = vm.Image,
                    ImageName = vm.ImageName,

                };
                try
                {
                    int result = EmployeeService.AddEmployee(EmployeeVModel);
                    if (result > 0)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee Cant Be Created");
                        return View(vm);
                    }
                }
                catch (Exception ex)
                {
                    if (webhost.IsDevelopment())
                    {
                        logger.LogError(ex.Message);
                        return View(vm);
                    }
                    else
                    {
                        throw;

                    }
                }
            }
            else
            {

                return View(vm);
            }
        }

        #endregion

        #region Employee's Update
        [HttpGet]
        public IActionResult Update(int? id)
        {

            if (id == null)
            {
                return BadRequest();
            }


            var emp = EmployeeService.GetEmployeeById(id.Value);
            if (emp == null) return NotFound();

            var EmployeeVModel = new EmployeeViewModel()
            {
              Id= emp.Id,
              Name= emp.Name,
              Address= emp.Address,
              Age= emp.Age,
              Salary= emp.Salary,
              IsActive= emp.IsActive,
              Email= emp.Email,
              HiringDate= emp.HiringDate,
              ImageName= emp.ImageName,
              
               
               };

           // ViewData["Departments_data"] = depart_Service.GetAllDepartment();
            return View(EmployeeVModel);
        }

        [HttpPost]
        public IActionResult Update([FromRoute] int id, EmployeeViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var EmployeeVModel = new UpdateEmployeeDto()
            {
                Id = vm.Id,
                Name = vm.Name,
                Address = vm.Address,
                Age = vm.Age,
                Salary = vm.Salary,
                IsActive = vm.IsActive,
                Email = vm.Email,
                HiringDate = vm.HiringDate,
                ImageName = vm.ImageName,
                Image= vm.Image,
            };
            try
            {
                int result = EmployeeService.UpdateEmployee(EmployeeVModel);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee Cant Be Updated");
                    return View(vm);
                }
            }
            catch (Exception ex)
            {
                if (webhost.IsDevelopment())
                {
                    logger.LogError(ex.Message);
                    return View(vm);

                }
                else
                {
                    throw;
                }
            }

        }

        #endregion
        #region Employee's Delete


        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null)
            {
                BadRequest();

            }
            var employee = EmployeeService.GetEmployeeById(id.Value);
            if (employee == null)
            {
                return NotFound();

            }
            return View(employee);
        }
        [HttpPost]
        public IActionResult Delete(int id)

        {
            try
            {

                int result = EmployeeService.DeleteEmployee(id);
                if (result > 0)
                    return RedirectToAction("Index");

                ModelState.AddModelError(string.Empty, "Employee Cant Be Deleted");
            }
            catch (Exception ex)
            {
                if (webhost.IsDevelopment())
                {
                    logger.LogError(ex.Message);

                }
                else
                {
                    throw;

                }
            }
            return View("Delete", new { id = id });

        }


        #endregion
    }
}
