using System.Collections;
using Me.VelfinVelasquez.Domain.Entities.User;

namespace Me.VelfinVelasquez.Domain.Entities.Order
{
    public class OrderEntity
    {
        public Guid Id { get; set; }
        public Guid BuyerUserId { get; set; }
        public string Status { get; set; } = "Pending"; // 'Pending' | 'Paid' | 'Cancelled'
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public UserEntity BuyerUser { get; set; } = default!;
        public ICollection.OrderItem.OrderItemEntity Items { get; set; } = new List<OrderItem.OrderItemEntity>();
    }
}
