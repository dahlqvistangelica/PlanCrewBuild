using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class MaterialUsage : IMaterialUsage
    {
        public virtual Guid MaterialUsageId { get; set; }
        public virtual IWorkTask WorkTask { get; set; }
        public virtual IMaterial Material { get; set; }
        public decimal QuantityPlanned { get; set; }
        public decimal QuantityUsed { get; set; }
        public decimal UnitPriceAtQuote { get; set; }
        public decimal WastePercentage { get; set; }
    }
}
