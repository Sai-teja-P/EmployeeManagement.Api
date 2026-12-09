using System;

namespace EmployeeManagementApi;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _empRepo;

    public EmployeeService(IEmployeeRepository empRepo)
    {
        _empRepo = empRepo;
    }

    public bool RegisterEmployee(Employee emp)
    {
        Console.WriteLine("RegisterEmployee service method executed");
        //Validate the employee object before adding it to the repository
        ValidateEmployee(emp);
        return _empRepo.AddEmployee(emp);
    }

    public Employee? FindEmployee(int empId)
    {
        return _empRepo.GetEmployeeById(empId);
    }

    public bool UpdateEmployee(Employee emp)
    {
        //Validate the employee object before adding it to the repository
        ValidateEmployee(emp);
        return _empRepo.UpdateEmployee(emp);
    }

    public bool DeleteEmployeeById(int empId)
    {
        //Validate the employee object before adding it to the repository
        ValidateEmployeeId(empId);
        return _empRepo.DeleteEmployeeById(empId);
    }

    public List<Employee> GetAllEmployees(string? department, decimal? minSalary, string? employeeName, string sortBy, bool isOrderDesc)
    {
        IEnumerable<Employee> lstFilteredEmployees, lstSortedEmployees, lstAllEmployees = _empRepo.GetAllEmployees();
        lstFilteredEmployees = ApplyFilter(lstAllEmployees, department, minSalary, employeeName);
        lstSortedEmployees = ApplySorting(lstFilteredEmployees, sortBy, isOrderDesc);
        return lstSortedEmployees.ToList();
    }

    private IEnumerable<Employee> ApplySorting(IEnumerable<Employee> lstEmployees, string sortBy, bool isOrderDesc)
    {
        switch (sortBy.ToLowerInvariant(), isOrderDesc)
        {
            case ("id", true):
                return lstEmployees.OrderByDescending(emp => emp.Id);
            case ("id", false):
                return lstEmployees.OrderBy(emp => emp.Id);

            case ("name", true):
                return lstEmployees.OrderByDescending(emp => emp.Name);
            case ("name", false):
                return lstEmployees.OrderBy(emp => emp.Name);

            case ("department", true):
                return lstEmployees.OrderByDescending(emp => emp.DeptName);
            case ("department", false):
                return lstEmployees.OrderBy(emp => emp.DeptName);

            case ("salary", true):
                return lstEmployees.OrderByDescending(emp => emp.Salary);
            case ("salary", false):
                return lstEmployees.OrderBy(emp => emp.Salary);

            default:
                throw new BusinessValidationException($"Invalid sortBy parameter: {sortBy}. Valid values are: id, name, department, salary.");
        }
    }

    private IEnumerable<Employee> ApplyFilter(IEnumerable<Employee> lstEmployees, string? department, decimal? minSalary, string? employeeName)
    {
        if (!string.IsNullOrWhiteSpace(department))
        {
            lstEmployees = lstEmployees.Where(emp => emp.DeptName.Equals(department, StringComparison.OrdinalIgnoreCase));
        }
        if (minSalary.HasValue)
        {
            lstEmployees = lstEmployees.Where(emp => emp.Salary >= minSalary);
        }
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            lstEmployees = lstEmployees.Where(emp => emp.Name.Contains(employeeName, StringComparison.OrdinalIgnoreCase));
        }
        return lstEmployees;
    }

    private void ValidateEmployee(Employee emp)
    {
        ArgumentNullException.ThrowIfNull(emp);
        // if (emp is null)
        // {
        //     throw new ArgumentNullException(nameof(emp), "Employee object cannot be null.");
        // }
        ValidateEmployeeId(emp.Id);
        if (string.IsNullOrWhiteSpace(emp.Name))
        {
            throw new BusinessValidationException("Employee name is not defined or contains only whitespace.");//, nameof(emp.Name));
        }
        else if (emp.Salary <= 0)
        {
            throw new BusinessValidationException("Employee salary must be greater than zero.");//nameof(emp.Salary),
        }
    }

    private void ValidateEmployeeId(int empId)
    {
        if (empId <= 0)
        {
            throw new BusinessValidationException("Employee ID must be greater than zero.");//nameof(empId), 
        }
    }
}
