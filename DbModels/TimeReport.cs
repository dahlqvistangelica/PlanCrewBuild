using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    internal class TimeReport : ITimeReport
    {
        public Guid TimeReportId { get; set; }
        public IWorkTask WorkTask { get; set; }
        public IEmployee Employee { get; set; }
        public DateTime Date { get; set; }
        public decimal HoursWorked { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}
