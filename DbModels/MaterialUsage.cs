using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    public class MaterialUsage : IMaterialUsage
    {
        public Guid MaterialUsageId { get; set; }
        public IWorkTask WorkTask { get; set; }
        public IMaterial Material { get; set; }
        public decimal QuantityPlanned { get; set; }
        public decimal QuantityUsed { get; set; }
        public decimal UnitPriceAtQuote { get; set; }
        public decimal WastePercentage { get; set; }
    }
}
