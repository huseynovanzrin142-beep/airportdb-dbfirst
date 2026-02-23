using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Pilot
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int CompanyId { get; set; }

    public bool IsActive { get; set; }

    public decimal Salary { get; set; }

    public string Rank { get; set; } = null!;

    public int? RouteId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<FlightPilot> FlightPilots { get; set; } = new List<FlightPilot>();

    public virtual Route? Route { get; set; }
}
