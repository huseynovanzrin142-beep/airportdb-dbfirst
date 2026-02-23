using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Route
{
    public int Id { get; set; }

    public string? FromAirportIata { get; set; }

    public string? ToAirportIata { get; set; }

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();

    public virtual Airport? FromAirportIataNavigation { get; set; }

    public virtual ICollection<Pilot> Pilots { get; set; } = new List<Pilot>();

    public virtual Airport? ToAirportIataNavigation { get; set; }
}
