using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Common;

namespace RestoOrderAPI.Core.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<MenuItem> MenuItems { get; set; }
        = new List<MenuItem>();
}