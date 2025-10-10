using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Demo_BLL.DTOs.EmployeeDto;
using Demo_BLL.Profiles;
using Demo_BLL.Services.Interfaces;
using Demo_DAL.Data.Repositories.Interfaces;
using Demo_DAL.Models.Employee;

namespace Demo_BLL.Services.Classes
{
    public class Employee_Service(IEmployee_Repository employee_Repository,IMapper _mapper) : IEmployee_Services
    {
        public IEnumerable<EmployeeDto> GetAllEmployee()
        {

            #region Old way
            //var emp= employee_Repository.GetAll();

            //  var emplist = emp.Select(e => new EmployeeDto
            //  {
            //      Id = e.Id,
            //      Name = e.Name,
            //      Age = e.Age,
            //      Salary = e.Salary,
            //      IsActive= e.IsActive,
            //      Email = e.Email,
            //      Gender=e.Gender.ToString(),
            //      EmployeeType = e.EmployeeType.ToString()
            //  });
            //  return emplist; 
            #endregion
            var emp= employee_Repository.GetAll();
            var EmplyeeDTo=_mapper.Map<IEnumerable<EmployeeDto>>(emp);
            return EmplyeeDTo;
        }



        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var emp = employee_Repository.GetById(id);
            if (emp == null) return null;
            #region Old way
          //  var empDto = new EmployeeDetailsDto()
            //{
            //    Id = emp.Id,
            //    Name = emp.Name,
            //    Age = emp.Age,
            //    Address = emp.Address,
            //    Salary = emp.Salary,
            //    IsActive = emp.IsActive,
            //    Email = emp.Email,
            //    PhoneNumber = emp.PhoneNumber,
            //    Gender = emp.Gender.ToString(),
            //    EmployeeType = emp.EmployeeType.ToString(),
            //    CreatedBy = emp.Created_By,
            //    CreatedOn = emp.Created_On,
            //    HiringDate = DateOnly.FromDateTime(emp.HiringDate),
            //    LastModifiedBy = emp.Last_Modified_By,
            //    LastModifiedOn = emp.Last_Mdifed_On
            //};
            //return empDto; 
            #endregion
            var empDto= _mapper.Map<EmployeeDetailsDto>(emp);
            return empDto;
        }


        public int AddEmployee(CreateEmployeeDto dto)
        {
            var empDto = _mapper.Map<Employee>(dto);
            var emp = employee_Repository.Add(empDto);
            return emp;

        }

        public int UpdateEmployee(UpdateEmployeeDto dto)
        {
            var empDto = _mapper.Map<Employee>(dto);
            var emp= employee_Repository.Update(empDto);
            return emp;
        }
        public bool DeleteEmployee(int id)
        {
           var emp=employee_Repository.GetById(id);
            if (emp == null) return false;
            else
            {
                emp.IsDeleted = true;
          
               return employee_Repository.Update(emp)>0 ?   true :   false ; 
                
            }
          
        }


    }
}
