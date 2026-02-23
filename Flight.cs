using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Cabin
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int BaggageLimit { get; set; }

    public virtual ICollection<AirplaneConfiguration> AirplaneConfigurations { get; set; } = new List<AirplaneConfiguration>();

    public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
