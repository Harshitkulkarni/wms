using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class Item
    {
       
            [Key]
            public int ItemId { get; set; }

            [Required]
            [MaxLength(100)]
            public string ItemCode { get; set; }

            [Required]
            [MaxLength(200)]
            public string ItemName { get; set; }

            [MaxLength(500)]
            public string Description { get; set; }

            [MaxLength(50)]
            public string Category { get; set; }

            public decimal Weight { get; set; }

            public decimal Volume { get; set; }

            [MaxLength(20)]
            public string StorageType { get; set; } // AMBIENT, COLD, FROZEN

            public bool IsFragile { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public DateTime? UpdatedAt { get; set; }

            // Navigation Properties
            public ICollection<InboundPurchaseOrder> InboundPurchaseOrders { get; set; }
           // public ICollection<Inventory> Inventories { get; set; }
        }
    
}
