using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    public class Project : IProject
    {
        public Guid ProjectId { get; set; }
        public IEmployee ProjectManagerId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public decimal TotalActualCost { get; set; }
        public decimal QuotedPrice { get; set; }
        public List<IEmployeeAssignment> AssignedEmployees { get; set; }
        public List<IMachineAssignment> AssignedMachines { get; set; }
    }
}
