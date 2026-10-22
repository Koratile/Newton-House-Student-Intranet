#nullable disable
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Common;
using NewtonHouse.Core.Dtos.Location;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationsController : ControllerBase
{
    private readonly DBContext _context;
    private readonly IMapper _mapper;

    public LocationsController(DBContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<LocationDto>>>> GetAll()
    {
        var list = await _context.Locations
            .AsNoTracking()
            .OrderBy(l => l.LocationName)
            .ToListAsync();

        return Ok(ApiResponse<IEnumerable<LocationDto>>.Ok(_mapper.Map<List<LocationDto>>(list)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<LocationDto>>> GetById(int id)
    {
        var loc = await _context.Locations.AsNoTracking()
            .FirstOrDefaultAsync(l => l.LocationID == id);

        if (loc is null)
            return NotFound(ApiResponse<LocationDto>.NotFound($"Location {id} not found."));

        return Ok(ApiResponse<LocationDto>.Ok(_mapper.Map<LocationDto>(loc)));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<LocationDto>>> Create([FromBody] CreateLocationDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var loc = _mapper.Map<Location>(dto);
        _context.Locations.Add(loc);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = loc.LocationID },
            ApiResponse<LocationDto>.Ok(_mapper.Map<LocationDto>(loc), "Location created."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ApiResponse<LocationDto>>> Update(int id, [FromBody] CreateLocationDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var loc = await _context.Locations.FindAsync(id);
        if (loc is null)
            return NotFound(ApiResponse<LocationDto>.NotFound($"Location {id} not found."));

        loc.LocationName = dto.LocationName;
        loc.MapURL = dto.MapURL;
        loc.LocationType = dto.LocationType;

        await _context.SaveChangesAsync();
        return Ok(ApiResponse<LocationDto>.Ok(_mapper.Map<LocationDto>(loc), "Location updated."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        var loc = await _context.Locations.FindAsync(id);
        if (loc is null)
            return NotFound(ApiResponse<object>.NotFound($"Location {id} not found."));

        _context.Locations.Remove(loc);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse<object>.Ok(null, "Location deleted."));
    }

    // =========================================================
    // NEW METHOD: SEED CAMPUS MAPS
    // =========================================================
    [HttpPost("seed-campus-maps")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<string>>> SeedCampusMaps()
    {
        // Check if we already seeded to prevent duplicates
        if (await _context.Locations.AnyAsync(l => l.LocationType == "CampusPoint"))
            return Ok(ApiResponse<string>.Ok("Campus maps already seeded."));


            // TEMPORARY MAP LINKS [NEED TO GO TO THE SCHOOL!!!!!!!!]
        var locations = new List<Location>
        {
            new() { LocationName = "Main Parking", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.123,28.456" },
            new() { LocationName = "Drop-off/Pick-up Zone", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.124,28.457" },
            new() { LocationName = "Sports Fields", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.125,28.458" },
            new() { LocationName = "Prep School", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.126,28.459" },
            new() { LocationName = "College", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.127,28.460" },
            new() { LocationName = "Aftercare", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.128,28.461" },
            new() { LocationName = "Hall", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.129,28.462" },
            new() { LocationName = "Tuckshop", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.130,28.463" },
            new() { LocationName = "Coffee on the go", LocationType = "CampusPoint", MapURL = "https://maps.google.com/?q=-26.131,28.464" }
        };

        _context.Locations.AddRange(locations);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.Ok($"{locations.Count} campus map points seeded successfully."));
    }
}