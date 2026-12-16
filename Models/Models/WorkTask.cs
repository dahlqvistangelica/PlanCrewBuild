using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class WorkTask : IWorkTask
    {
        public virtual Guid WorkTaskId { get; set; }
        public virtual IProject Project { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EstimatedHours { get; set; }
        public virtual List<IEmployeeAssignment> EmployeeAssignments { get; set; }
        public virtual List<IMachineAssignment> MachineAssignments { get; set; }
        public virtual List<IMaterialUsage> MaterialUsages { get; set; }
        public virtual List<ITimeReport> TimeReports { get; set; }
    }
}
