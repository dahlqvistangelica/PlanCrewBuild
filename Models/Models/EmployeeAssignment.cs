using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models;

public class EmployeeAssignment : IEmployeeAssignment
{
    public virtual Guid AssignmentId { get; set; }
    public virtual IWorkTask WorkTask { get; set; }
    public virtual IEmployee Employee { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal HourlyCostAtQuote { get; set; }
    public decimal AllocatedHours { get; set; }
    public EmployeeAssignment() { }
}
