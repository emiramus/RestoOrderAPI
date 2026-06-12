using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;
using RestoOrderAPI.Infrastructure.Data;

namespace RestoOrderAPI.Infrastructure.Repositories;

public class CategoryRepository
    : GenericRepository<Category>,
      ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(
        ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<Category?> GetByNameAsync(
        string name)
    {
        return await _context.Categories
            .FirstOrDefaultAsync(c => c.Name == name);
    }
}