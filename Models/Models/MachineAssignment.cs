using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models;

public class MachineAssignment : IMachineAssignment
{
    public virtual Guid MachineAssignmentId { get; set; }
    public virtual IWorkTask WorkTask { get; set; }
    public virtual IMachine Machine { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal HourlyCostAtQuote { get; set; }
}
