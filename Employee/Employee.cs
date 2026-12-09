using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApi;

public record Employee(
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive integer.")] int Id, 
    [Required(ErrorMessage = "Employee name is required.")] [MaxLength(100, ErrorMessage = "Employee name must be a string of maximum 100 characters.")] string Name, 
    [Required(ErrorMessage = "Department name is required.")] [MaxLength(50, ErrorMessage = "Department name must be a string of maximum 50 characters.")] string DeptName, 
    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Salary must be a positive decimal.", MinimumIsExclusive = true)] decimal Salary, 
    [EmailAddress(ErrorMessage = "Invalid email address format.")] string? Email, 
    string? ManagerName);
