using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class FlightPilot
{
    public int Id { get; set; }

    public string Role { get; set; } = null!;

    public int FlightId { get; set; }

    public int PilotId { get; set; }

    public virtual Flight Flight { get; set; } = null!;

    public virtual Pilot Pilot { get; set; } = null!;
}
