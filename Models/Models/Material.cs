using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class Material : IMaterial
    {
        public virtual Guid MaterialId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockQuantity { get; set; }
        public string PurchaseLocation { get; set; }
        public virtual List<IMaterialUsage> MaterialUsages { get; set; }
    }
}
