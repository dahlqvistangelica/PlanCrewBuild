using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    internal class Material : IMaterial
    {
        public Guid MaterialId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockQuantity { get; set; }
        public string PurchaseLocation { get; set; }
    }
}
