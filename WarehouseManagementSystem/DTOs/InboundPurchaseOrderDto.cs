namespace WarehouseManagementSystem.DTOs
{
    
        public class CreatePurchaseOrderDto
        {
            public int ItemId { get; set; }
            public int Quantity { get; set; }
            public string SupplierName { get; set; }
            public string PurchaseOrderNumber { get; set; }
            public DateTime ExpectedArrivalDate { get; set; }
        }

        public class InboundPurchaseOrderDto
        {
            public int InboundReceiptId { get; set; }
            public string ReceiptNumber { get; set; }
            public int ItemId { get; set; }
            public string ItemName { get; set; }
            public int Quantity { get; set; }
            public string SupplierName { get; set; }
            public string PurchaseOrderNumber { get; set; }
            public DateTime ExpectedArrivalDate { get; set; }
            public DateTime? ActualArrivalDate { get; set; }
            public string Status { get; set; }
            public string StagingLocationCode { get; set; }
        }

        public class CompleteReceivingDto
        {
            public int InboundReceiptId { get; set; }
            public int StagingLocationId { get; set; }
        }
    
}
