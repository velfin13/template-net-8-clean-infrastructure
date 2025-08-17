using Me.VelfinVelasquez.Domain.Entities.Batch;
using Me.VelfinVelasquez.Domain.Entities.Order;

namespace Me.VelfinVelasquez.Domain.Entities.OrderItem
{
    public class OrderItemEntity
    {
        // PK compuesta (OrderId, BatchId)
        public Guid OrderId { get; set; }
        public Guid BatchId { get; set; }

        public int Qty { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Subtotal => Qty * UnitPrice;

        public OrderEntity Order { get; set; } = default!;
        public BatchEntity Batch { get; set; } = default!;
    }
}
