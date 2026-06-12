using RestoOrderAPI.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Infrastructure.Data;

namespace RestoOrderAPI.Infrastructure.Repositories;

public class ReviewRepository
    : GenericRepository<Review>,
      IReviewRepository
{
    public ReviewRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }
}