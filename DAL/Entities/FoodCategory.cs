using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class FoodCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public virtual ICollection<Food> Foods { get; set; } = new List<Food>();
}
