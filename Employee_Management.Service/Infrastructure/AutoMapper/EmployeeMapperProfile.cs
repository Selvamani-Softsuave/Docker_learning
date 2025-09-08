using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Employee_Management.Entity.Models.ResponseDto;

namespace Employee_Management.Bussiness.Infrastructure.AutoMapper
{
    public class EmployeeMapperProfile : Profile
    {
        
        public EmployeeMapperProfile()
        {
            CreateMap<Employee,AddEmployeeDto>().ReverseMap();
            CreateMap<Employee, AllEmployeeReqDto>().ReverseMap();
            CreateMap<Employee,UpdateDto>().ReverseMap();
            CreateMap<Employee,DeleteDto>().ReverseMap();
         
        }

    }
}
