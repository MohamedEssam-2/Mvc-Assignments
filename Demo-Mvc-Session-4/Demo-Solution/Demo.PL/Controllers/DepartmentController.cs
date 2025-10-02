using Demo_BLL.Services;
using Demo_DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    public class DepartmentController(IDepartment_Service department_Service) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var department = department_Service.GetAllDepartmnets();
            return View(department);
        }
    }
}
