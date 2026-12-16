using Microsoft.AspNetCore.Identity;
using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class User: IdentityUser<Guid>
    {
        public Guid UserId { get; set; }
        public virtual IEmployee Employee { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

    }
}
