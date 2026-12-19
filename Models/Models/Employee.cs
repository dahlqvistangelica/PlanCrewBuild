using Models.Interfaces;
using Models.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models;

public class Employee: IEmployee
{
    public virtual Guid EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public decimal HourlyCost { get; set; }
    public string Role { get; set; }
    public bool IsActive { get; set; }
    public virtual User? User { get; set; }
    public virtual List<IEmployeeAssignment> EmployeeAssignments { get; set; }
    public virtual List<ITimeReport> TimeReports { get; set; }

    public Employee()
    { }
}
