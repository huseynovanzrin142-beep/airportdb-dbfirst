using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Seat
{
    public int Id { get; set; }

    public string SeatNumber { get; set; } = null!;

    public string? LocationType { get; set; }

    public int AirplaneId { get; set; }

    public int CabinId { get; set; }

    public virtual Airplane Airplane { get; set; } = null!;

    public virtual Cabin Cabin { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
