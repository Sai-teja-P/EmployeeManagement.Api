using System;

namespace EmployeeManagementApi;

public interface IEmployeeRepository
{
    public bool AddEmployee(Employee emp);
    public Employee? GetEmployeeById(int empId);
    public List<Employee> GetAllEmployees();
    public bool UpdateEmployee(Employee emp);
    public bool DeleteEmployeeById(int empId);
}
