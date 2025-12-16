
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WarehouseManagementSystem.Data;   // adjust to your namespace where ApplicationDbContext lives
using WarehouseManagementSystem.DTOs;
using WarehouseManagementSystem.Models; // Item entity namespace

namespace WarehouseManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/items/{id} - used by CreatedAtAction
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Item>> GetById(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/items - create a new item
        [HttpPost]
        public async Task<ActionResult<Item>> Create([FromBody] CreateItemDto dto)
        {
            // Basic guard checks (since DTO has no data annotations)
            if (dto == null)
                return BadRequest("Request body is required.");

            if (string.IsNullOrWhiteSpace(dto.ItemCode))
                return BadRequest("ItemCode is required.");

            if (string.IsNullOrWhiteSpace(dto.ItemName))
                return BadRequest("ItemName is required.");

            if (dto.Weight < 0)
                return BadRequest("Weight cannot be negative.");

            if (dto.Volume < 0)
                return BadRequest("Volume cannot be negative.");

            if (string.IsNullOrWhiteSpace(dto.StorageType))
                return BadRequest("StorageType is required.");

            // Optional: validate allowed storage types
            var allowedStorageTypes = new[] { "AMBIENT", "COLD", "FROZEN" };
            if (!allowedStorageTypes.Contains(dto.StorageType.ToUpperInvariant()))
                return BadRequest($"StorageType must be one of: {string.Join(", ", allowedStorageTypes)}");

            // Uniqueness check on ItemCode
            var exists = await _context.Items
                .AnyAsync(i => i.ItemCode == dto.ItemCode);
            if (exists)
                return Conflict($"ItemCode '{dto.ItemCode}' already exists.");

            // Map DTO -> Entity
            var item = new Item
            {
                ItemCode = dto.ItemCode,
                ItemName = dto.ItemName,
                Description = dto.Description,
                Category = dto.Category,
                Weight = dto.Weight,
                Volume = dto.Volume,
                StorageType = dto.StorageType,
                IsFragile = dto.IsFragile,
                CreatedAt = DateTime.Now,
                UpdatedAt = null
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            // 201 Created with Location header pointing to GetById
            return CreatedAtAction(nameof(GetById), new { id = item.ItemId }, item);
        }
    }
}