using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Entities;

namespace RestoOrderAPI.Core.Interfaces;

public interface IUserRepository
    : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}