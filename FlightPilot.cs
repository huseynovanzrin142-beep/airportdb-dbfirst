using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class Company
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string IataCode { get; set; } = null!;

    public virtual ICollection<Airplane> Airplanes { get; set; } = new List<Airplane>();

    public virtual ICollection<Pilot> Pilots { get; set; } = new List<Pilot>();

    public virtual ICollection<Route> Routes { get; set; } = new List<Route>();
}
