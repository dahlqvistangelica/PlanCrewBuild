using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Models.DTO;
using Models.Interfaces;
using Models.Models;
using Newtonsoft.Json;

namespace DbModels;

public class ProjectDbM : Project
{
    [Key]
    public override Guid ProjectId { get; set; }
    [NotMapped]
    public override User ProjectManager { get => ProjectManagerIdDbM; set => new NotImplementedException(); }
    [JsonIgnore]
    public virtual UserDbM ProjectManagerIdDbM { get; set; }
    public Guid ProjectManagerId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; }
    public decimal TotalEstimatedCost { get; set; }
    public decimal TotalActualCost { get; set; }
    public decimal QuotedPrice { get; set; }
    [NotMapped]
    public override List<IWorkTask> WorkTasks { get => WorkTaskDbMs?.ToList<IWorkTask>(); set=> new NotImplementedException(); }
    [JsonIgnore]
    public virtual List<WorkTaskDbM> WorkTaskDbMs { get; set; }

    public ProjectDbM() { }

    public ProjectDbM(ProjectCuDto dto)
    {
        ProjectId = Guid.NewGuid();
        UpdateFromDto(dto);
    }

    public ProjectDbM UpdateFromDto(ProjectCuDto dto)
    {
        Name = dto.Name;
        Description = dto.Description;
        ProjectManagerId = dto.ProjectManagerId;
        StartDate = dto.StartDate;
        EndDate = dto.EndDate;
        Status = dto.Status;
        TotalActualCost = dto.TotalActualCost;
        TotalEstimatedCost = dto.TotalEstimatedCost;
        QuotedPrice = dto.QuotedPrice;

        return this;
    }
}
