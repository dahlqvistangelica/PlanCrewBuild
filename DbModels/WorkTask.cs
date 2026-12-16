using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    public class WorkTask : IWorkTask
    {
        public Guid WorkTaskId { get; set; }
        public IProject Project { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EstimatedHours { get; set; }
    }
}
