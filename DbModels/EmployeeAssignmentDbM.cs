using Models.DTO;
using Models.Interfaces;
using Models.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace DbModels;

public class EmployeeAssignmentDbM : EmployeeAssignment
{
    [Key]
    public override Guid AssignmentId { get; set; }
    [NotMapped]
    public override IWorkTask WorkTask { get => WorkTaskDbM; set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual WorkTaskDbM WorkTaskDbM { get; set; }
    public Guid WorkTaskId { get; set; }
    [NotMapped]
    public override IEmployee Employee { get => EmployeeDbM; set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual EmployeeDbM EmployeeDbM { get; set; }
    public Guid EmployeeId { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    [Required]
    public DateTime EndDate { get; set; }
    public decimal HourlyCostAtQuote { get; set; }
    public decimal AllocatedHours { get; set; }
    public EmployeeAssignmentDbM() { }
    public EmployeeAssignmentDbM(EmployeeAssignmentCuDto dto)
    {
        AssignmentId = Guid.NewGuid();
        UpdateFromDto(dto);
    }
    public EmployeeAssignmentDbM UpdateFromDto(EmployeeAssignmentCuDto dto)
    {
        WorkTaskId = dto.WorkTaskId;
        EmployeeId = dto.EmployeeId;
        StartDate = dto.StartDate;
        EndDate = dto.EndDate;
        HourlyCostAtQuote = dto.HourlyCostAtQuote;
        AllocatedHours = dto.AllocatedHours;

        return this;
    }
}
