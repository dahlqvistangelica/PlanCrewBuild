using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

using Models.Models;
using Models.DTO;
using System.ComponentModel.DataAnnotations.Schema;
using Models.Interfaces;

namespace DbModels;

public class EmployeeDbM : Employee
{
    [Key]
    public override Guid EmployeeId { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public decimal HourlyCost { get; set; }
    [Required]
    public string Role { get; set; }
    public bool IsActive { get; set; }

    [NotMapped]
    public override User? User { get => UserDbM; set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual UserDbM? UserDbM { get; set; }
    public Guid? UserId { get; set; }
    [NotMapped]
    public override List<IEmployeeAssignment> EmployeeAssignments { get => EmployeeAssignmentsDbM.ToList<IEmployeeAssignment>(); set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual List<EmployeeAssignmentDbM> EmployeeAssignmentsDbM { get; set; }
    [NotMapped]
    public override List<ITimeReport> TimeReports { get => TimeReportsDbM.ToList<ITimeReport>(); set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual List<TimeReportDbM> TimeReportsDbM { get; set; }
    
    
    #region Constructors
    public EmployeeDbM()
    { }
    public EmployeeDbM(EmployeeCuDto dto)
    {
        EmployeeId = Guid.NewGuid();
        UpdateFromDTO(dto);
    }
    #endregion
    #region DTO-methods
    public EmployeeDbM UpdateFromDTO(EmployeeCuDto dto)
    {
        FirstName = dto.FirstName;
        LastName = dto.LastName;
        Email = dto.Email;
        HourlyCost = dto.HourlyCost;
        Role = dto.Role;
        IsActive = dto.IsActive;
        UserId = dto.UserId;

        return this;
    }
    #endregion
}

