using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models;

public class Employee: IEmployee
{
    public Guid EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public decimal HourlyCost { get; set; }
    public string Role { get; set; }
    public bool IsActive { get; set; }
    public User UserId { get; set; }
    User IEmployee.UserId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Employee()
    { }
}
