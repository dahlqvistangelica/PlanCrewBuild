using Models.Models;
using Models.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IEmployee
    {
        public Guid EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public decimal HourlyCost { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public User? User { get; set; }
        public List<IEmployeeAssignment> EmployeeAssignments { get; set; }
        public List<ITimeReport> TimeReports { get; set; }
    }
}
