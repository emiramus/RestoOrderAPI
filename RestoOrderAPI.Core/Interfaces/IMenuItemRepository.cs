using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Core.Interfaces;

public interface IMenuItemRepository
    : IGenericRepository<MenuItem>
{
    Task<IEnumerable<MenuItem>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? category,
        string? sortBy);
}