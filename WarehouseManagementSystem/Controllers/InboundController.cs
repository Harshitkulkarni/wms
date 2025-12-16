using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Serialization;
using WarehouseManagementSystem.Data;
using WarehouseManagementSystem.DTOs;
using WarehouseManagementSystem.Models;



namespace WarehouseManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InboundController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InboundController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("CreatePurchaseOrder")]
        public async Task<ActionResult<CreatePurchaseOrderDto>> CreatePurchaseOrder (CreatePurchaseOrderDto dto)
        {
            var item = await _context.Items.FindAsync(dto.ItemId);
            if (item == null) {
                return NotFound($"Item with ID {dto.ItemId} not found");
            }

            // Generate receipt number
            var receiptNumber = $"RCV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";

            // Create inbound receipt
            var receipt = new InboundPurchaseOrder
            {
                ReceiptNumber = receiptNumber,
                ItemId = dto.ItemId,
                Quantity = dto.Quantity,
                SupplierName = dto.SupplierName,
                PurchaseOrderNumber = dto.PurchaseOrderNumber,
                ExpectedArrivalDate = dto.ExpectedArrivalDate,
                Status = "PENDING",
                CreatedAt = DateTime.Now
            };

            _context.InboundPurchaseOrders.Add(receipt);
            await _context.SaveChangesAsync();

            var result = new InboundPurchaseOrderDto
            {
                InboundReceiptId = receipt.InboundReceiptId,
                ReceiptNumber = receipt.ReceiptNumber,
                ItemId = receipt.ItemId,
                ItemName = item.ItemName,
                Quantity = receipt.Quantity,
                SupplierName = receipt.SupplierName,
                PurchaseOrderNumber = receipt.PurchaseOrderNumber,
                ExpectedArrivalDate = receipt.ExpectedArrivalDate,
                Status = receipt.Status
            };

            return CreatedAtAction(nameof(GetPurchaseOrder), new { id = receipt.InboundReceiptId }, result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InboundPurchaseOrderDto>> GetPurchaseOrder (int id)
        {
            var receipt = await _context.InboundPurchaseOrders
                .Include(r => r.Item)
                .Include(r => r.StagingLocation)
                .FirstOrDefaultAsync(r => r.InboundReceiptId == id);

            if (receipt == null)
            {
                return NotFound();
            }

            var result = new InboundPurchaseOrderDto
            {
                InboundReceiptId = receipt.InboundReceiptId,
                ReceiptNumber = receipt.ReceiptNumber,
                ItemId = receipt.ItemId,
                ItemName = receipt.Item.ItemName,
                Quantity = receipt.Quantity,
                SupplierName = receipt.SupplierName,
                PurchaseOrderNumber = receipt.PurchaseOrderNumber,
                ExpectedArrivalDate = receipt.ExpectedArrivalDate,
                ActualArrivalDate = receipt.ActualArrivalDate,
                Status = receipt.Status,
                StagingLocationCode = receipt.StagingLocation?.LocationCode
            };

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<InboundPurchaseOrderDto>> GetAllPurchaseOrder()
        {
            var AllRecepits = await _context.InboundPurchaseOrders
                .Include(r => r.Item)
                .Include(r => r.StagingLocation)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var result = AllRecepits.Select(r => new InboundPurchaseOrderDto
            {
                InboundReceiptId = r.InboundReceiptId,
                ReceiptNumber = r.ReceiptNumber,
                ItemId = r.ItemId,
                ItemName = r.Item.ItemName,
                Quantity = r.Quantity,
                SupplierName = r.SupplierName,
                PurchaseOrderNumber = r.PurchaseOrderNumber,
                ExpectedArrivalDate = r.ExpectedArrivalDate,
                ActualArrivalDate = r.ActualArrivalDate,
                Status = r.Status,
                StagingLocationCode = r.StagingLocation?.LocationCode
            }).ToList();

            return Ok(result);
        }

        [HttpPost("CompleteReceiving")]
        public async Task<ActionResult<InboundPurchaseOrderDto>> CompleteReceiving(CompleteReceivingDto dto)
        {
            // Get receipt
            var receipt = await _context.InboundPurchaseOrders
                .Include(r => r.Item)
                .FirstOrDefaultAsync(r => r.InboundReceiptId == dto.InboundReceiptId);

            if (receipt == null)
            {
                return NotFound($"Inbound receipt with ID {dto.InboundReceiptId} not found");
            }

            if (receipt.Status != "PENDING")
            {
                return BadRequest($"Receipt is already in status: {receipt.Status}");
            }

            // Validate staging location
            var stagingLocation = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationId == dto.StagingLocationId
                    && l.LocationType == "INBOUND_STAGING");

            if (stagingLocation == null)
            {
                return NotFound($"Inbound staging location with ID {dto.StagingLocationId} not found");
            }

            // Check location compatibility
            if (stagingLocation.StorageType != receipt.Item.StorageType && stagingLocation.StorageType != "AMBIENT")
            {
                return BadRequest($"Location storage type {stagingLocation.StorageType} is not compatible with item storage type {receipt.Item.StorageType}");
            }

            // Update receipt
            receipt.ActualArrivalDate = DateTime.Now;
            receipt.StagingLocationId = dto.StagingLocationId;
            receipt.Status = "RECEIVED";
            receipt.UpdatedAt = DateTime.Now;

            // Mark location as occupied
            stagingLocation.IsOccupied = true;
            stagingLocation.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            var result = new InboundPurchaseOrderDto
            {
                InboundReceiptId = receipt.InboundReceiptId,
                ReceiptNumber = receipt.ReceiptNumber,
                ItemId = receipt.ItemId,
                ItemName = receipt.Item.ItemName,
                Quantity = receipt.Quantity,
                SupplierName = receipt.SupplierName,
                PurchaseOrderNumber = receipt.PurchaseOrderNumber,
                ExpectedArrivalDate = receipt.ExpectedArrivalDate,
                ActualArrivalDate = receipt.ActualArrivalDate,
                Status = receipt.Status,
                StagingLocationCode = stagingLocation.LocationCode
            };

            return Ok(result);
        }

        

    }
}
