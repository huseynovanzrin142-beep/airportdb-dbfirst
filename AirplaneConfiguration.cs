using System;
using System.Collections.Generic;

namespace ORMTask1.Models;

public partial class AirplaneConfiguration
{
    public int Id { get; set; }

    public int CabinId { get; set; }

    public int AirplaneId { get; set; }

    public virtual Airplane Airplane { get; set; } = null!;

    public virtual Cabin Cabin { get; set; } = null!;
}
