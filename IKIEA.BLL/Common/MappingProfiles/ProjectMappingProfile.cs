using AutoMapper;
using AutoMapper.Configuration.Conventions;
using IKIEA.BLL.Dto_s.EmployeeDto_s;
using IKIEA.DAL.Models.Employees;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IKIEA.BLL.Common.MappingProfiles
{
    public class ProjectMappingProfile:Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(m=>m.DepartmentName,options=>options.MapFrom(src=>src.depart.Name)).ReverseMap();
            CreateMap<Employee,EmployeeDetailsDto>()
                .ForMember(m=>m.DepartmentName,options=>options.MapFrom(src=>src.depart.Name)).ReverseMap();
            
            CreateMap<AddEmployeeDto, Employee>().ReverseMap();
            CreateMap<UpdateEmployeeDto,Employee>().ReverseMap();
            
            //IF Two Fields are diffrent in Coulmn name
            //CreateMap<UpdateEmployeeDto, Employee>().ReverseMap().ForMember(dest=>dest.Address,option=>option.MapFrom(src=>src.Address));

        }
    }
}
