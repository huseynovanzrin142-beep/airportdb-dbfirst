using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Flight
{
    public int Id { get; set; }

    public int AirplaneId { get; set; }

    public int RouteId { get; set; }

    public DateTime DepartureTime { get; set; }

    public DateTime ArrivalTime { get; set; }

    public virtual Airplane Airplane { get; set; } = null!;

    public virtual ICollection<FlightPilot> FlightPilots { get; set; } = new List<FlightPilot>();

    public virtual Route Route { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
