using System;
using System.Collections.Generic;

namespace atmpt4.Models;

public partial class PickupPoint
{
    public int Id { get; set; }

    public string PostIndex { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
