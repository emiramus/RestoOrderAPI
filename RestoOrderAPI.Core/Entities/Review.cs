using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Common;

namespace RestoOrderAPI.Core.Entities;

public class Review : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int MenuItemId { get; set; }

    public MenuItem MenuItem { get; set; } = null!;

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}
