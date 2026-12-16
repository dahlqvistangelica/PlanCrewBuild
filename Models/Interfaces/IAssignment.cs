using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IEmployeeAssignment
    {
        public Guid AssignmentId { get; set; }
        public IWorkTask WorkTask { get; set; }
        public IEmployee Employee { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal HourlyCostAtQuote { get; set; }
        public decimal AllocatedHours { get; set; }
    }
    public interface IMachineAssignment
    {
        public Guid MachineAssignmentId { get; set; }
        public IWorkTask WorkTask { get; set; }
        public IMachine Machine { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal HourlyCostAtQuote { get; set; }

    }
}
