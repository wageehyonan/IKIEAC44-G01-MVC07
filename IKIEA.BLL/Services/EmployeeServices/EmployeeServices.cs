using AutoMapper;
using IKIEA.BLL.Common.services.Attachment;
using IKIEA.BLL.Dto_s.DepartmentDto_s;
using IKIEA.BLL.Dto_s.EmployeeDto_s;
using IKIEA.DAL.Models.Employees;
using IKIEA.DAL.Reposatories.DepartmentRepo;
using IKIEA.DAL.Reposatories.EmployeeRepo;
using IKIEA.DAL.UOWs;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.BLL.Services.EmployeeServices
{
    public class EmployeeServices: IEmployeeServices
    {
        //private readonly IEmployeeReposatory _reposatory;
        private readonly IUOW _uow;
        private readonly IMapper mapper;
        private readonly IAttachmentService _attachmentService;

        public EmployeeServices(IUOW Uow,IMapper mapper,IAttachmentService attachmentService)

        {

           // this._reposatory = reposatory;
           this._uow = Uow;
            this.mapper = mapper;
            this._attachmentService = attachmentService;
        }

       

       

        public IEnumerable<EmployeeDto> GetAllEmployee() 
             => mapper.Map <IEnumerable<Employee>,IEnumerable<EmployeeDto>>(_uow._employeeReposatory.GetAll());

        public IEnumerable<EmployeeDto> GetSearchedEmployees(string? Search_value)
        {
            if (Search_value == null)
                return GetAllEmployee();
           else
                return  mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(_uow._employeeReposatory.GetAll(Search_value));

        }


        public EmployeeDetailsDto GetEmployeeById(int id)
            
            => mapper.Map<Employee,EmployeeDetailsDto>(_uow._employeeReposatory.GetByID(id));



        public int AddEmployee(AddEmployeeDto dto)
        {
            var emp = mapper.Map<AddEmployeeDto, Employee>(dto);
            emp.CreatedBy = 1;
            emp.CreatedOn=DateTime.Now;
            emp.LastModifiedBy = 1;
            emp.LastModifiedOn=DateTime.Now;

            if (dto.Image != null)
            {
                emp.ImageName= _attachmentService.UploadImage(dto.Image,"images");
            }
             _uow._employeeReposatory.Add(emp);
            return _uow.Complete();
        }

        public int UpdateEmployee(UpdateEmployeeDto dto)
        {
            var emp = mapper.Map<UpdateEmployeeDto, Employee>(dto);
            emp.LastModifiedBy = 1;

            if (dto.Image != null)
            {
                if (dto.ImageName != null)
                {
                    var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "images",emp.ImageName);
                    _attachmentService.DeleteImage(filepath);
                }
                emp.ImageName = _attachmentService.UploadImage(dto.Image,"images");

            }


            

            _uow._employeeReposatory.Update(emp);
            return _uow.Complete();

        }


        public int DeleteEmployee(int id)
        {
            var employee=_uow._employeeReposatory.GetByID(id);

          if (employee != null)
            {
                if (employee.ImageName != null)
                {
                    var filepath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","files","images",employee.ImageName);
                    _attachmentService.DeleteImage(filepath);
                }
                _uow._employeeReposatory.Delete(id);
                return _uow.Complete();
            }
          else
                { return 0; }
        }
    }
}
