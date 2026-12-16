using Models.Interfaces;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTO
{
    public class EmployeeCuDto
    {
        public Guid? EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public decimal HourlyCost { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public Guid? UserId { get; set; }
        public List<Guid> EmployeeAssignmentIds { get; set; }
        public List<Guid> TimeReportIds { get; set; }

        public EmployeeCuDto() { }
        public EmployeeCuDto(IEmployee model)
        {
            EmployeeId = model.EmployeeId;

            FirstName = model.FirstName;
            LastName = model.LastName;
            Email = model.Email;
            HourlyCost = model.HourlyCost;
            Role = model.Role;
            IsActive = model.IsActive;
            EmployeeAssignmentIds = model.EmployeeAssignments?.Select(ea => ea.AssignmentId).ToList();
            TimeReportIds = model.TimeReports?.Select(tr => tr.TimeReportId).ToList();
        }
    }

    public class EmployeeAssignmentCuDto
    {
        public Guid? AssignmentId { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal HourlyCostAtQuote { get; set; }
        public decimal AllocatedHours { get; set; }

        public EmployeeAssignmentCuDto() { }
        public EmployeeAssignmentCuDto(IEmployeeAssignment model)
        {
            AssignmentId = model.AssignmentId;
            WorkTaskId = model.WorkTask.WorkTaskId;
            EmployeeId = model.Employee.EmployeeId;
            StartDate = model.StartDate;
            EndDate = model.EndDate;
            HourlyCostAtQuote = model.HourlyCostAtQuote;
            AllocatedHours = model.AllocatedHours;
        }

    }

    public class MachineCuDto
    { 
        public Guid? MachineId { get; set; }
        public string MachineName { get; set; }
        public string Model { get; set; }
        public decimal HourlyCost { get; set; }
        public string Status { get; set; }
        public List<Guid> MachineAssignmentIds { get; set; }
        public MachineCuDto(IMachine model)
        {
            MachineId = model.MachineId;
            MachineName = model.MachineName;
            Model = model.Model;
            HourlyCost = model.HourlyCost;
            Status = Status;
            MachineAssignmentIds = model.MachineAssignments?.Select(ma => ma.MachineAssignmentId).ToList();
        }

    }

    public class MachineAssignmentCuDto
    {
        public Guid? MachineAssignmentId { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid MachineId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal HourlyCostAtQuote { get; set; }
        public MachineAssignmentCuDto() { }
        public MachineAssignmentCuDto(IMachineAssignment model)
        {
            MachineAssignmentId = model.MachineAssignmentId;
            WorkTaskId = model.WorkTask.WorkTaskId;
            MachineId = model.Machine.MachineId;
            StartDate = model.StartDate;
            EndDate = model.EndDate;
            HourlyCostAtQuote = model.HourlyCostAtQuote;
        }
    }

    public class MaterialCuDto
    {
        public Guid? MaterialId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal UnitCost { get; set; }
        public decimal StockQuantity { get; set; }
        public string PurchaseLocation { get; set; }
        public List<Guid> MaterialUsageIds { get; set; }

        public MaterialCuDto(IMaterial model)
        {
            MaterialId = model.MaterialId;
            Name = model.Name;
            Unit = model.Unit;
            UnitCost = model.UnitCost;
            StockQuantity = model.StockQuantity;
            PurchaseLocation = model.PurchaseLocation;
            MaterialUsageIds = model.MaterialUsages?.Select(mu => mu.MaterialUsageId).ToList();
        }
    }
    public class MaterialUsageCuDto
    {
        public Guid? MaterialUsageId { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid MaterialId { get; set; }
        public decimal QuantityPlanned { get; set; }
        public decimal QuantityUsed { get; set; }
        public decimal UnitPriceAtQuote { get; set; }
        public decimal WastePercentage { get; set; }
        public MaterialUsageCuDto(IMaterialUsage model)
        {
            MaterialUsageId = model.MaterialUsageId;
            WorkTaskId = model.WorkTask.WorkTaskId;
            MaterialId = model.Material.MaterialId;
            QuantityPlanned = model.QuantityPlanned;
            QuantityUsed = model.QuantityUsed;
            UnitPriceAtQuote = model.UnitPriceAtQuote;
            WastePercentage = model.WastePercentage;
        }
    }
    public class ProjectCuDto
    {
        public Guid? ProjectId { get; set; }
        public Guid ProjectManagerId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal TotalEstimatedCost { get; set; }
        public decimal TotalActualCost { get; set; }
        public decimal QuotedPrice { get; set; }
        public List<Guid> WorkTaskIds { get; set; }
        public ProjectCuDto(IProject model)
        {
            ProjectId = model.ProjectId;
            ProjectManagerId = model.ProjectManager.UserId;
            Name = model.Name;
            Description = model.Description;
            StartDate = model.StartDate;
            EndDate = model.EndDate;
            Status = model.Status;
            TotalEstimatedCost = model.TotalEstimatedCost;
            TotalActualCost = model.TotalActualCost;
            QuotedPrice = model.QuotedPrice;
            WorkTaskIds = model.WorkTasks.Select(wt => wt.WorkTaskId).ToList();
        }
    }

    public class TimeReportCuDto
    {
        public Guid? TimeReportId { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public decimal HoursWorked { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public TimeReportCuDto(ITimeReport model)
        {
            TimeReportId = model.TimeReportId;
            WorkTaskId = model.WorkTask.WorkTaskId;
            EmployeeId = model.Employee.EmployeeId;
            Date = model.Date;
            HoursWorked = model.HoursWorked;
            Description = model.Description;
            Status = model.Status;
        }
    }

    public class WorkTaskCuDto
    {
        public Guid? WorkTaskId { get; set; }
        public Guid ProjectId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public decimal EstimatedHours { get; set; }
        public List<Guid> EmployeeAssignmentIds { get; set; }
        public List<Guid> MachineAssignmentIds { get; set; }
        public List<Guid> MaterialUsageIds { get; set; }
        public List<Guid> TimeReportIds { get; set; }
        public WorkTaskCuDto(IWorkTask model)
        {
            WorkTaskId = model.WorkTaskId;
            ProjectId = model.Project.ProjectId;
            Name = model.Name;
            Description = model.Description;
            StartDate = model.StartDate;
            EndDate = model.EndDate;
            Status = model.Status;
            EstimatedHours = model.EstimatedHours;
            EmployeeAssignmentIds = model.EmployeeAssignments.Select(ea => ea.AssignmentId).ToList();
            MachineAssignmentIds = model.MachineAssignments.Select(ma => ma.MachineAssignmentId).ToList();
            MaterialUsageIds = model.MaterialUsages.Select(mu => mu.MaterialUsageId).ToList();
            TimeReportIds = model.TimeReports.Select(tr => tr.TimeReportId).ToList();
        }
    }

}
