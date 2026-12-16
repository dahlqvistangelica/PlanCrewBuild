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
    public class TimeReportDbM : TimeReport
    {
        [Key]
        public override Guid TimeReportId { get; set; }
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
        public DateTime Date { get; set; }
        public decimal HoursWorked { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }

        public TimeReportDbM() { }

        public TimeReportDbM(TimeReportCuDto dto)
        {
            TimeReportId = Guid.NewGuid();
            UpdateFromDto(dto);
        }
        public TimeReportDbM UpdateFromDto(TimeReportCuDto dto)
        {
            WorkTaskId = dto.WorkTaskId;
            EmployeeId = dto.EmployeeId;
            Date = dto.Date;
            HoursWorked = dto.HoursWorked;
            Description = dto.Description;
            Status = dto.Status;

            return this;
        }
    }
}
