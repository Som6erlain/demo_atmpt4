using System;
using System.Collections.Generic;

namespace atmpt4.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public Supplier() { }

    public Supplier (int id, string name)
    {
        Id = id;
        Name = name;
    }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
