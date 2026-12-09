using System;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi;

[ApiController]
/*
The important distinction is that [ApiController] primarily enables API-specific controller behaviors.
These include:
- Automatic HTTP 400 responses for invalid model state.
- Improved parameter binding inference.
- API-specific error response conventions.
- Attribute-routing requirements.
*/
[Route("employees")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public ObjectResult GetAllEmployees([FromQuery] string? department = null, [FromQuery] decimal? minSalary = null,
    [FromQuery(Name = "search")] string? employeeName = null, [FromQuery] string sortBy = nameof(Employee.Id), [FromQuery(Name = "descending")] bool isOrderDesc = false)
    {
        return Ok(_employeeService.GetAllEmployees(department, minSalary, employeeName, sortBy, isOrderDesc));
    }

    [HttpGet("{empId}")]//action-level routing
    public ActionResult<Employee> GetEmployeeById(int empId)
    {
        Employee? selectedEmployee = _employeeService.FindEmployee(empId);

        if (selectedEmployee is not null)
            return selectedEmployee;

        return Problem($"Employee Id:{empId}, is not found", HttpContext.Request.Path, StatusCodes.Status404NotFound, "Employee not found");
    }

    [HttpPost]
    public ActionResult<Employee> RegisterEmployee([FromBody] Employee employee)
    {
        bool flgIsEmployeeRegistered = _employeeService.RegisterEmployee(employee);
        if (flgIsEmployeeRegistered)
            return CreatedAtAction(nameof(GetEmployeeById), new { empId = employee.Id }, employee);
        else
        {
            return Problem($"Employee Id:{employee.Id}, is already registered", HttpContext.Request.Path, StatusCodes.Status409Conflict, "Employee registration failed");
        }
    }

    [HttpPut("{empId}")]
    public ActionResult<Employee> UpdateEmployee([FromRoute] int empId, [FromBody] Employee employee)
    {
        if (empId != employee.Id)
            return Problem($"Employee Id in the route: ({empId}) does not match the Employee Id in the request body: ({employee.Id}).", HttpContext.Request.Path, StatusCodes.Status400BadRequest, "Employee Id mismatch");

        bool flgIsEmployeeUpdated = _employeeService.UpdateEmployee(employee);

        if (!flgIsEmployeeUpdated)
            return Problem($"Employee Id:{empId}, is not found", HttpContext.Request.Path, StatusCodes.Status404NotFound, "Employee not found");

        return NoContent();
    }

    [HttpDelete("{empId}")]
    public ActionResult<Employee> DeleteEmployee(int empId)
    {
        bool flgIsEmployeeDeleted = _employeeService.DeleteEmployeeById(empId);

        if (!flgIsEmployeeDeleted)
            return Problem($"Employee Id:{empId}, is not found", HttpContext.Request.Path, StatusCodes.Status404NotFound, "Employee not found");

        return NoContent();
    }
}
