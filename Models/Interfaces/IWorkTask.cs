using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IWorkTask
    {
        public Guid WorkTaskId { get; set; }
        public IProject Project { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EstimatedHours { get; set; }
        public List<IEmployeeAssignment> EmployeeAssignments { get; set; }
        public List<IMachineAssignment> MachineAssignments { get; set; }
        public List<IMaterialUsage> MaterialUsages { get; set; }
        public List<ITimeReport> TimeReports { get; set; }

    }
}
