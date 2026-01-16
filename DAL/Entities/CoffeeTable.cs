using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class CoffeeTable
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
}
