using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class TimeReport : ITimeReport
    {
        public virtual Guid TimeReportId { get; set; }
        public virtual IWorkTask WorkTask { get; set; }
        public virtual IEmployee Employee { get; set; }
        public DateTime Date { get; set; }
        public decimal HoursWorked { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
    }
}
