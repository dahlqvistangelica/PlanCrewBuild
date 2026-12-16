using Microsoft.AspNetCore.Identity;
using Models.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Models.Models;

namespace DbModels
{
    public class UserDbM: User
    {
        [Key]
        public Guid UserId { get; set; }
        [NotMapped]
        public override IEmployee Employee { get => EmployeeDbM; set => new NotImplementedException(); }
        [JsonIgnore]
        public virtual EmployeeDbM EmployeeDbM { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

    }
}
