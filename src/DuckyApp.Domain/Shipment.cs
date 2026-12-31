using DuckyApp.Domain.Enums;

namespace DuckyApp.Domain
{
    public class Shipment
    {
        public int Id { get; set; }

        public DeliveryMethod DeliveryMethod { get; set; }

        public int ServiceFee { get; set; }

        public string? ProxyService { get; set; }

        public int OtherFee { get; set; }

        public int InternationalShippingFee { get; set; }

        public string? Notes { get; set; }

        public List<PurchaseOrder> Orders { get; set; } = [];
    }
}
