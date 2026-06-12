using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestoOrderAPI.Application.DTOs.Reviews;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewRepository _repository;
    private readonly IMapper _mapper;

    public ReviewsController(
        IReviewRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reviews =
            await _repository.GetAllAsync();

        return Ok(
            _mapper.Map<IEnumerable<ReviewDto>>(
                reviews));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        var review =
            await _repository.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        return Ok(
            _mapper.Map<ReviewDto>(
                review));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateReviewDto dto)
    {
        var review =
            _mapper.Map<Review>(dto);

        await _repository.AddAsync(review);

        return Ok(
            _mapper.Map<ReviewDto>(review));
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateReviewDto dto)
    {
        var review =
            await _repository.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        _mapper.Map(dto, review);

        await _repository.UpdateAsync(review);

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var review =
            await _repository.GetByIdAsync(id);

        if (review == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}