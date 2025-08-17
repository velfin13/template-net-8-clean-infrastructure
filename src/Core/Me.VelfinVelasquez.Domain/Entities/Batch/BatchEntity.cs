using Me.VelfinVelasquez.Domain.Entities.SupplierProduct;

namespace Me.VelfinVelasquez.Domain.Entities.Batch
{
    public class BatchEntity
    {
        public Guid Id { get; set; }
        public Guid SupplierProductId { get; set; }
        public string LotCode { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQty { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public SupplierProductEntity SupplierProduct { get; set; } = default!;
        public ICollection<OrderItem.OrderItemEntity> OrderItems { get; set; } = new List<OrderItem.OrderItemEntity>();
    }
}
