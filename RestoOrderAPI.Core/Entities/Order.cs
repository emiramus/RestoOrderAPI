using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Common;

namespace RestoOrderAPI.Core.Entities;

public class Order : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public string Status { get; set; } = "Pending";

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}