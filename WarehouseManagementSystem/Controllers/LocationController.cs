using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.DTOs;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LocationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/Location/Create
        [HttpPost("Create")]
        public async Task<ActionResult<LocationDto>> CreateLocation([FromBody] CreateLocationDto dto)
        {
            // Generate location code
            var locationCode = $"{dto.Area}-{dto.Zone}-{dto.Aisle}-{dto.Bay}-{dto.Level}-{dto.Position}";

            // Check if location code already exists
            var existingLocation = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationCode == locationCode);

            if (existingLocation != null)
            {
                return BadRequest($"Location with code {locationCode} already exists");
            }

            var location = new Location
            {
                Area = dto.Area,
                Zone = dto.Zone,
                Aisle = dto.Aisle,
                Bay = dto.Bay,
                Level = dto.Level,
                Position = dto.Position,
                LocationCode = locationCode,
                LocationType = dto.LocationType,
                StorageType = dto.StorageType,
                Capacity = dto.Capacity,
                IsOccupied = false,
                CreatedAt = DateTime.Now
            };

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            var result = new LocationDto
            {
                LocationId = location.LocationId,
                LocationCode = location.LocationCode,
                Area = location.Area,
                Zone = location.Zone,
                Aisle = location.Aisle,
                Bay = location.Bay,
                Level = location.Level,
                Position = location.Position,
                LocationType = location.LocationType,
                StorageType = location.StorageType,
                Capacity = location.Capacity,
                IsOccupied = location.IsOccupied
            };

            return CreatedAtAction(nameof(GetLocation), new { id = location.LocationId }, result);
        }

        // GET: api/Location/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LocationDto>> GetLocation(int id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            var result = new LocationDto
            {
                LocationId = location.LocationId,
                LocationCode = location.LocationCode,
                Area = location.Area,
                Zone = location.Zone,
                Aisle = location.Aisle,
                Bay = location.Bay,
                Level = location.Level,
                Position = location.Position,
                LocationType = location.LocationType,
                StorageType = location.StorageType,
                Capacity = location.Capacity,
                IsOccupied = location.IsOccupied
            };

            return Ok(result);
        }

        // GET: api/Location/All
        [HttpGet("All")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetAllLocations()
        {
            var locations = await _context.Locations
                .OrderBy(l => l.LocationCode)
                .ToListAsync();

            var result = locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationCode = l.LocationCode,
                Area = l.Area,
                Zone = l.Zone,
                Aisle = l.Aisle,
                Bay = l.Bay,
                Level = l.Level,
                Position = l.Position,
                LocationType = l.LocationType,
                StorageType = l.StorageType,
                Capacity = l.Capacity,
                IsOccupied = l.IsOccupied
            }).ToList();

            return Ok(result);
        }

        // GET: api/Location/ByType/{locationType}
        [HttpGet("ByType/{locationType}")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetLocationsByType(string locationType)
        {
            var locations = await _context.Locations
                .Where(l => l.LocationType == locationType)
                .OrderBy(l => l.LocationCode)
                .ToListAsync();

            var result = locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationCode = l.LocationCode,
                Area = l.Area,
                Zone = l.Zone,
                Aisle = l.Aisle,
                Bay = l.Bay,
                Level = l.Level,
                Position = l.Position,
                LocationType = l.LocationType,
                StorageType = l.StorageType,
                Capacity = l.Capacity,
                IsOccupied = l.IsOccupied
            }).ToList();

            return Ok(result);
        }

        // GET: api/Location/Available/{storageType}
        [HttpGet("Available/{storageType}")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetAvailableLocations(string storageType)
        {
            var locations = await _context.Locations
                .Where(l => l.LocationType == "STORAGE"
                    && !l.IsOccupied
                    && l.StorageType == storageType)
                .OrderBy(l => l.LocationCode)
                .ToListAsync();

            var result = locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationCode = l.LocationCode,
                Area = l.Area,
                Zone = l.Zone,
                Aisle = l.Aisle,
                Bay = l.Bay,
                Level = l.Level,
                Position = l.Position,
                LocationType = l.LocationType,
                StorageType = l.StorageType,
                Capacity = l.Capacity,
                IsOccupied = l.IsOccupied
            }).ToList();

            return Ok(result);
        }

        // PUT: api/Location/Update/{id}
        [HttpPut("Update/{id}")]
        public async Task<ActionResult<LocationDto>> UpdateLocation(int id, CreateLocationDto dto)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            // Update location code
            var newLocationCode = $"{dto.Area}-{dto.Zone}-{dto.Aisle}-{dto.Bay}-{dto.Level}-{dto.Position}";

            // Check if new location code conflicts with another location
            if (newLocationCode != location.LocationCode)
            {
                var existingLocation = await _context.Locations
                    .FirstOrDefaultAsync(l => l.LocationCode == newLocationCode && l.LocationId != id);

                if (existingLocation != null)
                {
                    return BadRequest($"Location with code {newLocationCode} already exists");
                }
            }

            location.Area = dto.Area;
            location.Zone = dto.Zone;
            location.Aisle = dto.Aisle;
            location.Bay = dto.Bay;
            location.Level = dto.Level;
            location.Position = dto.Position;
            location.LocationCode = newLocationCode;
            location.LocationType = dto.LocationType;
            location.StorageType = dto.StorageType;
            location.Capacity = dto.Capacity;
            location.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var result = new LocationDto
            {
                LocationId = location.LocationId,
                LocationCode = location.LocationCode,
                Area = location.Area,
                Zone = location.Zone,
                Aisle = location.Aisle,
                Bay = location.Bay,
                Level = location.Level,
                Position = location.Position,
                LocationType = location.LocationType,
                StorageType = location.StorageType,
                Capacity = location.Capacity,
                IsOccupied = location.IsOccupied
            };

            return Ok(result);
        }
        /*
        // DELETE: api/Location/Delete/{id}
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult> DeleteLocation(int id)
        {
            var location = await _context.Locations
                .Include(l => l.Inventories)
                .FirstOrDefaultAsync(l => l.LocationId == id);

            if (location == null)
            {
                return NotFound();
            }

            // Check if location has inventory
            if (location.Inventories != null && location.Inventories.Any())
            {
                return BadRequest("Cannot delete location with existing inventory");
            }

            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        */

        // GET: api/Location/InboundStaging/Available
        [HttpGet("InboundStaging/Available")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetAvailableInboundStaging()
        {
            var locations = await _context.Locations
                .Where(l => l.LocationType == "INBOUND_STAGING" && !l.IsOccupied)
                .OrderBy(l => l.LocationCode)
                .ToListAsync();

            var result = locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationCode = l.LocationCode,
                Area = l.Area,
                Zone = l.Zone,
                Aisle = l.Aisle,
                Bay = l.Bay,
                Level = l.Level,
                Position = l.Position,
                LocationType = l.LocationType,
                StorageType = l.StorageType,
                Capacity = l.Capacity,
                IsOccupied = l.IsOccupied
            }).ToList();

            return Ok(result);
        }

        // GET: api/Location/OutboundStaging/Available
        [HttpGet("OutboundStaging/Available")]
        public async Task<ActionResult<IEnumerable<LocationDto>>> GetAvailableOutboundStaging()
        {
            var locations = await _context.Locations
                .Where(l => l.LocationType == "OUTBOUND_STAGING" && !l.IsOccupied)
                .OrderBy(l => l.LocationCode)
                .ToListAsync();

            var result = locations.Select(l => new LocationDto
            {
                LocationId = l.LocationId,
                LocationCode = l.LocationCode,
                Area = l.Area,
                Zone = l.Zone,
                Aisle = l.Aisle,
                Bay = l.Bay,
                Level = l.Level,
                Position = l.Position,
                LocationType = l.LocationType,
                StorageType = l.StorageType,
                Capacity = l.Capacity,
                IsOccupied = l.IsOccupied
            }).ToList();

            return Ok(result);
        }
    }
}
