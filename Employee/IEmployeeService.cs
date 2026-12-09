using System;

namespace EmployeeManagementApi;

public interface IEmployeeService
{
    public bool RegisterEmployee(Employee emp);
    public Employee? FindEmployee(int empId);
    public List<Employee> GetAllEmployees(string? department, decimal? minSalary, string? employeeName, string sortBy, bool isOrderDesc);
    public bool UpdateEmployee(Employee emp);
    public bool DeleteEmployeeById(int empId);
}
