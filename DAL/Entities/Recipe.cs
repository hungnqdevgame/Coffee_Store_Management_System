using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Recipe
{
    public int Id { get; set; }

    public int FoodId { get; set; }

    public int MaterialId { get; set; }

    public decimal Amount { get; set; }

    public virtual Food Food { get; set; } = null!;

    public virtual Material Material { get; set; } = null!;
}
