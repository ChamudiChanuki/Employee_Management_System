using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeesController(EmployeeService service) => _service = service;

        // Endpoint 1: Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest req)
        {
            var created = await _service.CreateAsync(req);
            return Created($"/api/employees/{created.Id}", created);
        }

        // Endpoint 2: Get
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(list);
        }
    }
}
