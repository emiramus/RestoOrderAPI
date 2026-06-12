using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using RestoOrderAPI.Infrastructure.Data;

namespace RestoOrderAPI.Infrastructure.Repositories;

public class OrderRepository
    : GenericRepository<Order>,
      IOrderRepository
{
    public OrderRepository(ApplicationDbContext context)
        : base(context)
    {
    }
}