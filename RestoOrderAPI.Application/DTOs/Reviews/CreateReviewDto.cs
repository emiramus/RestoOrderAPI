using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoOrderAPI.Application.DTOs.Reviews;

public class CreateReviewDto
{
    public int UserId { get; set; }

    public int MenuItemId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}