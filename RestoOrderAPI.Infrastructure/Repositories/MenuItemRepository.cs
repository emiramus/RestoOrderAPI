using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using RestoOrderAPI.Infrastructure.Data;

namespace RestoOrderAPI.Infrastructure.Repositories;

public class MenuItemRepository
    : GenericRepository<MenuItem>,
      IMenuItemRepository
{
    public MenuItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<MenuItem>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? category,
        string? sortBy)
    {
        var query = _context.MenuItems
            .Include(x => x.Category)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(x => x.Category.Name == category);
        }

        if (sortBy?.ToLower() == "price")
        {
            query = query.OrderBy(x => x.Price);
        }
        else if (sortBy?.ToLower() == "pricedesc")
        {
            query = query.OrderByDescending(x => x.Price);
        }
        else if (sortBy?.ToLower() == "name")
        {
            query = query.OrderBy(x => x.Name);
        }
        else
        {
            query = query.OrderBy(x => x.Id);
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}