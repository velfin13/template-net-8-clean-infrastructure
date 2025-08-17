using Me.VelfinVelasquez.Domain.Entities.Product;
using Me.VelfinVelasquez.Domain.Entities.User;

namespace Me.VelfinVelasquez.Domain.Entities.Wishlist
{
    public class WishlistEntity
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ProductId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public UserEntity User { get; set; } = default!;
        public ProductEntity Product { get; set; } = default!;
    }
}
