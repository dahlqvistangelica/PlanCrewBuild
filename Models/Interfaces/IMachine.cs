using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interfaces
{
    public interface IMachine
    {
        public Guid MachineId { get; set; }
        public string MachineName { get; set; }
        public string Model { get; set; }
        public decimal HourlyCost { get; set; }
        public string Status { get; set; }
        public List<IMachineAssignment> MachineAssignments { get; set; }
    }
}
