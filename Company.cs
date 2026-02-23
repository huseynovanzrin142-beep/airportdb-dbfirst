using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Airport
{
    public string IataCode { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Country { get; set; } = null!;

    public virtual ICollection<Route> RouteFromAirportIataNavigations { get; set; } = new List<Route>();

    public virtual ICollection<Route> RouteToAirportIataNavigations { get; set; } = new List<Route>();
}
