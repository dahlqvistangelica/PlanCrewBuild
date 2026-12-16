using Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models;

public class Machine : IMachine
{
    public Guid MachineId { get; set; }
    public string MachineName { get; set; }
    public string Model { get; set; }
    public decimal HourlyCost { get; set; }
    public string Status { get; set; }
}
