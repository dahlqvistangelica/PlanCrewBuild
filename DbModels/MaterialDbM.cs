using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;

namespace DbModels
{
    public class MaterialDbM : Material
    {
        [Key]
        public override Guid MaterialId { get; set; }
        [Required]
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockQuantity { get; set; }
        public string PurchaseLocation { get; set; }
        [NotMapped]
        public override List<IMaterialUsage> MaterialUsages { get => MaterialUsagesDbM.ToList<IMaterialUsage>(); set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual List<MaterialUsageDbM> MaterialUsagesDbM { get; set; }
        public MaterialDbM() { }
        public MaterialDbM(MaterialCuDto dto)
        {
            MaterialId = Guid.NewGuid();
            UpdateFromDto(dto);
        }
        public MaterialDbM UpdateFromDto(MaterialCuDto dto)
        {
            Name = dto.Name;
            Unit = dto.Unit;
            UnitCost = dto.UnitCost;
            StockQuantity = dto.StockQuantity;
            PurchaseLocation = dto.PurchaseLocation;

            return this;
        }
    }
}
