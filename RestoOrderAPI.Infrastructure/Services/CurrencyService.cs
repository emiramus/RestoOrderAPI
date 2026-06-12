using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.Infrastructure.Services;

public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _httpClient;

    public CurrencyService(
        HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string?> GetRates()
    {
        return await _httpClient.GetStringAsync(
            "https://open.er-api.com/v6/latest/USD");
    }
}