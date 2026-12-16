using Microsoft.AspNet.Identity;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IProject
    {
        public Guid ProjectId { get; set; }
        public User ProjectManager { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public decimal TotalActualCost { get; set; }
        public decimal QuotedPrice { get; set; }
        public List<IWorkTask> WorkTasks { get; set; }
    }
}
