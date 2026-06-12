using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestoOrderAPI.Application.DTOs.MenuItems;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuItemsController : ControllerBase
{
    private readonly IMenuItemRepository _repository;
    private readonly IMapper _mapper;

    public MenuItemsController(
        IMenuItemRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        int pageNumber = 1,
        int pageSize = 10,
        string? category = null,
        string? sortBy = null)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            category,
            sortBy);

        return Ok(
            _mapper.Map<IEnumerable<MenuItemDto>>(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        return Ok(
            _mapper.Map<MenuItemDto>(item));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMenuItemDto dto)
    {
        var item = _mapper.Map<MenuItem>(dto);

        item.IsAvailable = true;

        await _repository.AddAsync(item);

        return Ok(
            _mapper.Map<MenuItemDto>(item));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateMenuItemDto dto)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        _mapper.Map(dto, item);

        await _repository.UpdateAsync(item);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}