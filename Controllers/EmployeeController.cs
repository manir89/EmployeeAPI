using aspnetcore.Services;
using Microsoft.AspNetCore.Mvc;


namespace aspnetcore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController:ControllerBase
    {

        private readonly IEmployeeService _employeeservice;

        public EmployeeController(IEmployeeService employeeservice)
        {
            _employeeservice = employeeservice;

        }
        [HttpGet]
        public IActionResult GetEmployee()
        {
            var result = new
            {
                Serviceid = _employeeservice.GetServiceId(),
                Name = _employeeservice.GetEmployeeName(),
                Message = "Employee Api working successfully"
            };
            return Ok(result);
        }
    }
}
