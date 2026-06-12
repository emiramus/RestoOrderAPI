using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Common;

namespace RestoOrderAPI.Core.Entities;

public class Reservation : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }

    public string Status { get; set; } = "Pending";
}