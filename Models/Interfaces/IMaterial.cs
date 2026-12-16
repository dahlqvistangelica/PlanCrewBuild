using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IMaterial
    {
        public Guid MaterialId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockQuantity { get; set; }
        public string PurchaseLocation { get; set; }
        public List<IMaterialUsage> MaterialUsages { get; set; }

    }

    public interface IMaterialUsage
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
