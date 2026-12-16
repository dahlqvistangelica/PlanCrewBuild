using Microsoft.AspNet.Identity;
using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class Project : IProject
    {
        public virtual Guid ProjectId { get; set; }
        public virtual User ProjectManager { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public decimal TotalActualCost { get; set; }
        public decimal QuotedPrice { get; set; }
        public virtual List<IWorkTask> WorkTasks { get; set; }
    }
}
