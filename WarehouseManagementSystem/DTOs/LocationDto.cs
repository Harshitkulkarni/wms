namespace WarehouseManagementSystem.DTOs
{
    public class CreateLocationDto
    {
        public string Area { get; set; }
        public string Zone { get; set; }
        public string Aisle { get; set; }
        public string Bay { get; set; }
        public string Level { get; set; }
        public string Position { get; set; }
        public string LocationType { get; set; }
        public string StorageType { get; set; }
        public decimal Capacity { get; set; }
    }

    public class LocationDto
    {
        public int LocationId { get; set; }
        public string LocationCode { get; set; }
        public string Area { get; set; }
        public string Zone { get; set; }
        public string Aisle { get; set; }
        public string Bay { get; set; }
        public string Level { get; set; }
        public string Position { get; set; }
        public string LocationType { get; set; }
        public string StorageType { get; set; }
        public decimal Capacity { get; set; }
        public bool IsOccupied { get; set; }
    }
}
