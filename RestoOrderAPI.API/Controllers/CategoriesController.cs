using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestoOrderAPI.Application.DTOs.Categories;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _repository;
    private readonly IMapper _mapper;

    public CategoriesController(
        ICategoryRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories =
            await _repository.GetAllAsync();

        return Ok(
            _mapper.Map<IEnumerable<CategoryDto>>(
                categories));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        var category =
            await _repository.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        return Ok(
            _mapper.Map<CategoryDto>(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCategoryDto dto)
    {
        var existingCategory =
            await _repository.GetByNameAsync(dto.Name);

        if (existingCategory != null)
            return BadRequest("Category already exists.");

        var category =
            _mapper.Map<Category>(dto);

        await _repository.AddAsync(category);

        return Ok(
            _mapper.Map<CategoryDto>(category));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateCategoryDto dto)
    {
        var category =
            await _repository.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        var existingCategory =
            await _repository.GetByNameAsync(dto.Name);

        if (existingCategory != null &&
            existingCategory.Id != id)
        {
            return BadRequest(
                "Category already exists.");
        }

        _mapper.Map(dto, category);

        await _repository.UpdateAsync(category);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var category =
            await _repository.GetByIdAsync(id);

        if (category == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}