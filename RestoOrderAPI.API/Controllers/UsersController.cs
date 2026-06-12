using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestoOrderAPI.Application.DTOs.Users;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

public UsersController(
    IUserRepository repository,
    IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users =
            await _repository.GetAllAsync();

        return Ok(
            _mapper.Map<IEnumerable<UserDto>>(users));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user =
            await _repository.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        return Ok(
            _mapper.Map<UserDto>(user));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserDto dto)
    {
        var user =
            _mapper.Map<User>(dto);

        await _repository.AddAsync(user);

        return Ok(
            _mapper.Map<UserDto>(user));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateUserDto dto)
    {
        var user =
            await _repository.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        _mapper.Map(dto, user);

        await _repository.UpdateAsync(user);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);

        return NoContent();
    }

}
