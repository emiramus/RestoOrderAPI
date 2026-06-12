using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoOrderAPI.Application.DTOs.Reservations;

public class UpdateReservationDto
{
    public DateTime ReservationDate { get; set; }

    public int NumberOfGuests { get; set; }

    public string Status { get; set; } = string.Empty;
}