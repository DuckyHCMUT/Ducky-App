namespace DuckyApp.Domain
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        // Shipmentへの外部キー。まだ受け取っていない注文はnull
        public int? ShipmentId { get; set; }

        public required string ShopName { get; set; }

        public DateOnly OrderDate { get; set; }

        public int DomesticShippingFee { get; set; }
        
        public int ServiceFee { get; set; }

        public List<PurchaseItem> Items { get; set; } = [];
    }
}
