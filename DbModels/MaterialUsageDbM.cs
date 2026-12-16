using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;

namespace DbModels
{
    public class MaterialUsageDbM : MaterialUsage
    {
        [Key]
        public virtual Guid MaterialUsageId { get; set; }
        [NotMapped]
        public override IWorkTask WorkTask { get => WorkTaskDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual WorkTaskDbM WorkTaskDbM { get; set; }
        public Guid WorkTaskId { get; set; }
        [NotMapped]
        public override IMaterial Material { get => MaterialDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual MaterialDbM MaterialDbM { get; set; }
        public Guid MaterialId { get; set; }
        public decimal QuantityPlanned { get; set; }
        public decimal QuantityUsed { get; set; }
        public decimal UnitPriceAtQuote { get; set; }
        public decimal WastePercentage { get; set; }

        public MaterialUsageDbM() { }

        public MaterialUsageDbM(MaterialUsageCuDto dto)
        {
            MaterialUsageId = Guid.NewGuid();
            UpdateFromDto(dto);
        }
        public MaterialUsage UpdateFromDto(MaterialUsageCuDto dto)
        {
            WorkTaskId = dto.WorkTaskId;
            MaterialId = dto.MaterialId;
            QuantityPlanned = dto.QuantityPlanned;
            QuantityUsed = dto.QuantityUsed;
            UnitPriceAtQuote = dto.UnitPriceAtQuote;
            WastePercentage = dto.WastePercentage;

            return this;
        }
    }
}
