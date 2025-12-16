
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseManagementSystem.Models
{
    public class InboundPurchaseOrder
    {
        [Key]
        public int InboundReceiptId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReceiptNumber { get; set; }

        [Required]
        public int ItemId { get; set; }

        [ForeignKey("ItemId")]
        public Item Item { get; set; }

        public int Quantity { get; set; }

        [MaxLength(100)]
        public string SupplierName { get; set; }

        [MaxLength(50)]
        public string PurchaseOrderNumber { get; set; }

        public DateTime ExpectedArrivalDate { get; set; }

        public DateTime? ActualArrivalDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } // PENDING, RECEIVED, PUTAWAY_PENDING

        public int? StagingLocationId { get; set; }

        [ForeignKey("StagingLocationId")]
        public Location StagingLocation { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
       // public PutawayTask PutawayTask { get; set; }
    }
}
