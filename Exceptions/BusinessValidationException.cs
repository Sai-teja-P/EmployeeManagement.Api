using System;

namespace EmployeeManagementApi;

public class BusinessValidationException : Exception{
    public BusinessValidationException(string message) : base(message){ }
}