using System;

namespace EmployeeManagementApi;

//For ordinary interface members, methods are implicitly/defaultly public.
//When a class implements the interface implicitly, its method must be public:

public class EmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _lstAllEmployees = new();
    private readonly object _lock = new();
    public EmployeeRepository()
    {
        InitAllEmployees();
    }
    public bool AddEmployee(Employee emp)
    {
        lock (_lock)
        {
            if (_lstAllEmployees.Any(x => x.Id == emp.Id))
            {
                return false;
            }
            _lstAllEmployees.Add(emp);
            return true;
        }
    }

    public Employee? GetEmployeeById(int empId)
    {
        lock (_lock)
        {
            return _lstAllEmployees.FirstOrDefault(x => x.Id == empId);
        }
    }
    //encapsulation issue fixed by returning a copy of the list instead of the original list.
    public List<Employee> GetAllEmployees()
    {
        lock (_lock)
        {
            return _lstAllEmployees.ToList();
        }
    }

    public bool UpdateEmployee(Employee emp)
    {
        lock (_lock)
        {
            int index = _lstAllEmployees.FindIndex(x => x.Id == emp.Id);
            if (index >= 0)
            {
                _lstAllEmployees[index] = emp;
                return true;
            }
            return false;
        }
    }

    public bool DeleteEmployeeById(int empId)
    {
        lock (_lock)
        {
            return _lstAllEmployees.RemoveAll(x => x.Id == empId) > 0;
        }
    }

    private void InitAllEmployees()
    {
        Employee empRec1 = new Employee(1, "Sai", "Support", 50000, "str@gmail.com", "Paris");
        Employee empRec2 = empRec1 with { Id = 2, Name = "Prassana", DeptName = "IT", Salary = 60000, Email = null, ManagerName = null };
        Employee empRec3 = empRec1 with { Id = 3, Name = "Bramha", DeptName = "HR", Salary = 55000, Email = "bramha@gmail.com", ManagerName = null };
        //lock (_lock), not required as singleton lifetime is used to instantiate this class and the constructor is called only once during the application lifetime.
        {
            _lstAllEmployees.AddRange(empRec1, empRec2, empRec3);
        }
    }
}
