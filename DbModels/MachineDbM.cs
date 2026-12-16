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
    public class MachineDbM : Machine
    {
        [Key]
        public override Guid MachineId { get; set; }
        [Required]
        public string MachineName { get; set; }
        public string Model { get; set; }
        [Required]
        public decimal HourlyCost { get; set; }
        public string Status { get; set; }
        [NotMapped]
        public override List<IMachineAssignment> MachineAssignments { get => MachineAssignmentsDbM.ToList<IMachineAssignment>(); set; }
        [JsonIgnore]
        public virtual List<MachineAssignmentDbM>MachineAssignmentsDbM { get; set; }
        public MachineDbM() { }
        public MachineDbM(MachineCuDto dto)
        { 
            MachineId = Guid.NewGuid();
            UpdateFromDto(dto);
        }
        public MachineDbM UpdateFromDto(MachineCuDto dto)
        {
            MachineName = dto.MachineName;
            Model = dto.Model;
            HourlyCost = dto.HourlyCost;
            Status = dto.Status;
            return this;
        }
    }
}
