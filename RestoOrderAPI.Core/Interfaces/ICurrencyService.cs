using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoOrderAPI.Core.Interfaces;

public interface ICurrencyService
{
    Task<string?> GetRates();
}
