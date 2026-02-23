using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string TailNumber { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public int CompanyId { get; set; }

    public virtual ICollection<AirplaneConfiguration> AirplaneConfigurations { get; set; } = new List<AirplaneConfiguration>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();

    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
}
