using System;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementApi;

public class EmployeeDbContext : DbContext
{
    public DbSet<EmployeeEntity> EmployeesDbSet { get; set; }
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
    {

    }
}
