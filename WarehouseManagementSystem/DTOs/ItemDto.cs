namespace WarehouseManagementSystem.DTOs
{
    public class CreateItemDto
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public string StorageType { get; set; }
        public bool IsFragile { get; set; }
    }

    public class ItemDto
    {
        public int ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Weight { get; set; }
        public decimal Volume { get; set; }
        public string StorageType { get; set; }
        public bool IsFragile { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
