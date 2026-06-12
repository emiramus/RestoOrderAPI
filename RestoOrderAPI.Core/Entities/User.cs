using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Common;
using RestoOrderAPI.Core.Enums;

namespace RestoOrderAPI.Core.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public ICollection<Order> Orders { get; set; }
        = new List<Order>();

    public ICollection<Review> Reviews { get; set; }
        = new List<Review>();

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();
}