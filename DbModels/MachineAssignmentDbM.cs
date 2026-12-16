using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DbModels
{
    public class MachineAssignmentDbM : MachineAssignment
    {
        [Key]
        public override Guid MachineAssignmentId { get; set; }
        [NotMapped]
        public override IWorkTask WorkTask { get => WorkTaskDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual WorkTaskDbM WorkTaskDbM { get; set; }
        public Guid WorkTaskId { get; set; }
        [NotMapped]
        public override IMachine Machine { get => MachineDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual MachineDbM MachineDbM { get; set; }
        public Guid MachineId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal HourlyCostAtQuote { get; set; }
        public MachineAssignmentDbM() { }
        public MachineAssignmentDbM(MachineAssignmentCuDto dto)
        {
            MachineAssignmentId = Guid.NewGuid();
            UpdateFromDto(dto);
        
        }
        public MachineAssignmentDbM UpdateFromDto(MachineAssignmentCuDto dto)
        {
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            HourlyCostAtQuote = dto.HourlyCostAtQuote;
            WorkTaskId = dto.WorkTaskId;
            MachineId = dto.MachineId;

            return this;
        
        }
    }
}
