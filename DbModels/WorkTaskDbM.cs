using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DbModels
{
    public class WorkTaskDbM : WorkTask
    {
        [Key]
        public Guid? WorkTaskId { get; set; }
        [NotMapped]
        public override IProject Project { get => ProjectDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual ProjectDbM ProjectDbM { get; set; }
        public Guid ProjectId { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EstimatedHours { get; set; }
        [NotMapped]
        public override List<IEmployeeAssignment> EmployeeAssignments { get => EmployeeAssignmentsDbM.ToList<IEmployeeAssignment>(); set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual List<EmployeeAssignmentDbM> EmployeeAssignmentsDbM { get; set; }

        [NotMapped]
        public override List<IMachineAssignment> MachineAssignments { get => MachineAssignmentsDbM.ToList<IMachineAssignment>(); set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual List<MachineAssignmentDbM> MachineAssignmentsDbM { get; set; }

        [NotMapped]
        public override List<IMaterialUsage> MaterialUsages { get => MaterialUsagesDbM.ToList<IMaterialUsage>(); set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual List<MaterialUsageDbM> MaterialUsagesDbM { get; set; }

        [NotMapped]
        public override List<ITimeReport> TimeReports { get => TimeReportsDbM.ToList<ITimeReport>(); set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual List<TimeReportDbM> TimeReportsDbM { get; set; }
        public WorkTaskDbM() { }
        public WorkTaskDbM(WorkTaskCuDto dto)
        {
            WorkTaskId = Guid.NewGuid();
            UpdateFromDto(dto);
        }
        public WorkTaskDbM UpdateFromDto(WorkTaskCuDto dto)
        {
            ProjectId = dto.ProjectId;
            Name = dto.Name;
            Description = dto.Description;
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            Status = dto.Status;
            EstimatedHours = dto.EstimatedHours;
            return this;
        }
    }
}
