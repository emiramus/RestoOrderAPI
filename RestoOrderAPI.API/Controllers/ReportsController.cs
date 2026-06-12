using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestoOrderAPI.Core.Interfaces;
using RestoOrderAPI.Infrastructure.Data;
using RestoOrderAPI.Infrastructure.Services;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private readonly ICurrencyService _currencyService;
    private readonly ApplicationDbContext _context;

    public ReportsController(
    ICurrencyService currencyService,
    ApplicationDbContext context)
    {
        _currencyService = currencyService;
        _context = context;
    }

    [HttpGet("summary")]
    public IActionResult Summary()
    {
        return Ok(new
        {
            Message = "RestoOrderAPI Report",
            GeneratedAt = DateTime.UtcNow
        });
    }

    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new
        {
            Status = "Healthy"
        });
    }

    [HttpGet("currency")]
    public async Task<IActionResult> Currency()
    {
        var data = await _currencyService.GetRates();

        return Ok(data);
    }

    [HttpGet("orders-count")]
    public async Task<IActionResult> OrdersCount()
    {
        var count = await _context.Orders.CountAsync();

        return Ok(count);
    }

    [HttpGet("users-count")]
    public async Task<IActionResult> UsersCount()
    {
        var count = await _context.Users.CountAsync();

        return Ok(count);
    }

    [HttpGet("menuitems-count")]
    public async Task<IActionResult> MenuItemsCount()
    {
        var count = await _context.MenuItems.CountAsync();

        return Ok(count);
    }
}