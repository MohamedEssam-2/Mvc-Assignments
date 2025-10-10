using System.Net;
using Demo_BLL.DTOs.DepartmentDto;
using Demo_BLL.DTOs.EmployeeDto;
using Demo_BLL.Services.Classes;
using Demo_BLL.Services.Interfaces;
using Demo_DAL.Models.Shared.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Demo.PL.Controllers
{
    public class EmployeeController(IEmployee_Services employee_Services, IWebHostEnvironment _enviroment) : Controller
    {
        #region Index
        public IActionResult Index()
        {
            var e = employee_Services.GetAllEmployee();
            return View(e);
        }
        #endregion

        #region Create
        #region Create Get
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #region Create Post
        [HttpPost]
        public IActionResult Create(CreateEmployeeDto dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var res = employee_Services.AddEmployee(dto);
                    if (res > 0) return RedirectToAction(nameof(Index));
                    else
                    {
                        ModelState.AddModelError("", "Employee cant be added");
                        return View(dto);
                    }
                }
                catch (Exception ex)
                {
                    if (_enviroment.IsDevelopment())
                    {
                        ModelState.AddModelError("", ex.Message);
                        return View(dto);
                    }
                    else
                    {
                        return View(dto);
                    }
                }
            }
            else
            {
                return View();
            }

        }

        #endregion
        #endregion

        #region Details
        #region Details GEt
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var emp = employee_Services.GetEmployeeById(id.Value);
            if (emp is null) return NotFound();
            return View(emp);
        }
        #endregion
        #endregion

        #region Edit
        #region Edit Get
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var emp = employee_Services.GetEmployeeById(id.Value);
            if (emp is null) return NotFound();

            var dto = new UpdateEmployeeDto
            {
                Id = emp.Id,
                Name = emp.Name,
                Age = emp.Age,
                Address = emp.Address,
                Email = emp.Email,
                PhoneNumber = emp.PhoneNumber,
                Salary = emp.Salary,
                HiringDate = emp.HiringDate,
                IsActive = emp.IsActive,
                EmployeeType = Enum.Parse<EmployeeType>(emp.EmployeeType),
                Gender = Enum.Parse<Gender>(emp.Gender),

            };

            return View(dto);
        }
        #endregion
        #region Edit Post
        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, UpdateEmployeeDto dto)
        {
            if (id is null) return BadRequest();
            if (!ModelState.IsValid) return View(dto);
            try
            {
                #region Old way 
                //using view models 

                //var deptForUpdate = new Update_Department_Dto(viewModel)
                //{
                //    Id = viewModel.Id,
                //    Name = viewModel.Name,
                //    Code = viewModel.Code,
                //    Description = viewModel.Description,
                //    DateOfCreation = viewModel.DateOfCreation
                //}; 
                #endregion
                var res = employee_Services.UpdateEmployee(dto);
                if (res > 0) return RedirectToAction(nameof(Index));
                else
                {
                    return View(dto);
                }

            }
            catch (Exception e)
            {
                return View(dto);
            }
        }
    
    #endregion
    #endregion

    #region Delete
     [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool is_deleted = employee_Services.DeleteEmployee(id);
                if (is_deleted) return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError("", "Failed to delete department.");

                    return RedirectToAction(nameof(Delete), new { id = id });
                }
            }
            catch (Exception ex)
            {
                if (_enviroment.IsDevelopment())
                {
                    //Development
                    ModelState.AddModelError("", ex.Message);
                    return View();
                }
                else
                {
                    //Deployment
                    return View();
                }
            }
        }

        #endregion
    } 
}

