using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        [Required]
        [MaxLength(10)]
        public string Area { get; set; } // A1, A2, etc.

        [Required]
        [MaxLength(10)]
        public string Zone { get; set; } // Z1, Z2, etc.

        [Required]
        [MaxLength(10)]
        public string Aisle { get; set; } // A1, A2, etc.

        [Required]
        [MaxLength(10)]
        public string Bay { get; set; } // B1, B2, etc.

        [Required]
        [MaxLength(10)]
        public string Level { get; set; } // L1, L2, etc.

        [Required]
        [MaxLength(10)]
        public string Position { get; set; } // P01, P02, etc.

        [Required]
        [MaxLength(50)]
        public string LocationCode { get; set; } // A1-Z1-A3-B2-L1-P04

        [MaxLength(20)]
        public string LocationType { get; set; } // INBOUND_STAGING, STORAGE, OUTBOUND_STAGING

        [MaxLength(20)]
        public string StorageType { get; set; } // AMBIENT, COLD, FROZEN

        public decimal Capacity { get; set; }

        public bool IsOccupied { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        //public ICollection<Inventory> Inventories { get; set; }
        //public ICollection<PutawayTask> PutawayTasks { get; set; }
    }
}
