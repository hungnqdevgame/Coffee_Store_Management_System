using System;
using System.Collections.Generic;

namespace DAL.Entities;

public partial class Bill
{
    public int Id { get; set; }

    public DateTime DateCheckIn { get; set; }

    public DateTime? DateCheckOut { get; set; }

    public int TableId { get; set; }

    public int Status { get; set; }

    public int? Discount { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? CreatedBy { get; set; }

    public virtual ICollection<BillInfo> BillInfos { get; set; } = new List<BillInfo>();

    public virtual CoffeeTable Table { get; set; } = null!;
}
