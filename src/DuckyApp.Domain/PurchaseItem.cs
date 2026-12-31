namespace DuckyApp.Domain
{
    public class PurchaseItem
    {
        public int Id { get; set; }

        // PurchaseOrderへの外部キー
        public int PurchaseOrderId { get; set; }

        public required string ProductName { get; set; }

        public int Quantity { get; set; }

        public int Subtotal { get; set; }
    }
}
