namespace Me.VelfinVelasquez.Domain.Entities.User
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Buyer"; // 'Admin' | 'Buyer'
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Wishlist.WishlistEntity> Wishlists { get; set; } = new List<Wishlist.WishlistEntity>();
        public ICollection<Order.OrderEntity> Orders { get; set; } = new List<Order.OrderEntity>();
    }
}
