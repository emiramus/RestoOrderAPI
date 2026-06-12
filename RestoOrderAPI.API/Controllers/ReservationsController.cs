using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestoOrderAPI.Application.DTOs.Reservations;
using RestoOrderAPI.Core.Entities;
using RestoOrderAPI.Core.Interfaces;

namespace RestoOrderAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationRepository _repository;
    private readonly IMapper _mapper;

    public ReservationsController(
        IReservationRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var reservations =
            await _repository.GetAllAsync();

        return Ok(
            _mapper.Map<IEnumerable<ReservationDto>>(
                reservations));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        var reservation =
            await _repository.GetByIdAsync(id);

        if (reservation == null)
            return NotFound();

        return Ok(
            _mapper.Map<ReservationDto>(
                reservation));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateReservationDto dto)
    {
        var reservation =
            _mapper.Map<Reservation>(dto);

        reservation.Status = "Pending";

        await _repository.AddAsync(
            reservation);

        return Ok(
            _mapper.Map<ReservationDto>(
                reservation));
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateReservationDto dto)
    {
        var reservation =
            await _repository.GetByIdAsync(id);

        if (reservation == null)
            return NotFound();

        _mapper.Map(dto, reservation);

        await _repository.UpdateAsync(
            reservation);

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var reservation =
            await _repository.GetByIdAsync(id);

        if (reservation == null)
            return NotFound();

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}