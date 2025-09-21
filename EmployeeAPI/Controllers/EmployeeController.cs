using EmployeeAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetEmployees()
        {
            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Mostakima", Department ="IT", salary = 50000 },
                new Employee { Id = 2, Name = "Dola", Department ="HR", salary = 40000 },
                new Employee { Id = 3, Name = "Mim", Department ="Accounts", salary = 45000 },
            };
            return Ok (employees);

        }
    }
}
