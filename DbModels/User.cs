using Microsoft.AspNetCore.Identity;
using PlanCrewBuild.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlanCrewBuild.Core.Models
{
    public class User: IdentityUser<Guid>
    {
        public Guid UserId { get; set; }
        public IEmployee Employee { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

    }
}
