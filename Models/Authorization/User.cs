using Microsoft.AspNetCore.Identity;
using Models.Interfaces;

namespace Models.Authorization;
public class User: IdentityUser<Guid>
{
        public virtual IEmployee Employee { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
}