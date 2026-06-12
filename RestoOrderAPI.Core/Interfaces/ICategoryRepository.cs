using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Core.Interfaces;

public interface ICategoryRepository
    : IGenericRepository<Category>
{
    Task<Category?> GetByNameAsync(string name);
}