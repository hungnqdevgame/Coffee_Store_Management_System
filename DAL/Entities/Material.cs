using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Material
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal? MinQuantity { get; set; }

    public decimal? PricePerUnit { get; set; }

    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
